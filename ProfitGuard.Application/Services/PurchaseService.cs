
using ProfitGuard.Application.DTOs.Purchase;
using ProfitGuard.Application.DTOs.Supplier;
using ProfitGuard.Application.Interfaces;
using ProfitGuard.Domain.Entities;

namespace ProfitGuard.Application.Services
{
    public class PurchaseService : IPurchaseService
    {
        private readonly IPurchaseRepository _repository;

        public PurchaseService(IPurchaseRepository repository)
        {
            _repository = repository;
        }

        // Calculate payment status
        private string GetPaymentStatus(decimal paid, decimal total)
        {
            if (paid == 0)
                return "Unpaid";

            if (paid >= total)
                return "Paid";

            return "Partial";
        }

        // GET ALL PURCHASES
        public async Task<List<Purchase>> GetPurchasesAsync()
        {
            return await _repository.GetAllAsync();
        }

        // GET PURCHASE BY ID
        public async Task<Purchase?> GetPurchaseByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        // CREATE PURCHASE
        public async Task<Purchase> CreatePurchaseAsync(
            PurchaseCreateDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
                throw new ArgumentException(
                    "At least one product is required.");

            if (!await _repository.SupplierExistsAsync(dto.SupplierId))
                throw new ArgumentException("Invalid SupplierId.");

            if (dto.Items.Any(i =>
                i.ProductId <= 0 ||
                i.Quantity <= 0 ||
                i.PurchasePrice <= 0))
            {
                throw new ArgumentException(
                    "Product, quantity and purchase price must be valid.");
            }

            var productIds = dto.Items
                .Select(i => i.ProductId)
                .Distinct()
                .ToList();

            var products =
                await _repository.GetProductsByIdsAsync(productIds);

            if (products.Count != productIds.Count)
                throw new ArgumentException(
                    "One or more products do not exist.");

            decimal totalAmount = dto.Items.Sum(
                i => i.Quantity * i.PurchasePrice);

            if (dto.PaidAmount < 0)
                throw new ArgumentException(
                    "Paid amount cannot be negative.");

            if (dto.PaidAmount > totalAmount)
                throw new ArgumentException(
                    "Paid amount cannot exceed total purchase amount.");

            if (dto.PaidAmount > 0 &&
                string.IsNullOrWhiteSpace(dto.PaymentMethod))
            {
                throw new ArgumentException(
                    "Payment method is required for initial payment.");
            }

            var firstItem = dto.Items.First();

            var purchase = new Purchase
            {
                SupplierId = dto.SupplierId,
                PurchaseDate = dto.PurchaseDate,
                DueDate = dto.DueDate,

                // Legacy columns
                ProductId = firstItem.ProductId,
                Quantity = firstItem.Quantity,
                PurchasePrice = firstItem.PurchasePrice,

                TotalAmount = totalAmount,
                PaidAmount = dto.PaidAmount,

                PaymentStatus = GetPaymentStatus(
                    dto.PaidAmount, totalAmount),

                Items = dto.Items.Select(i => new PurchaseItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    PurchasePrice = i.PurchasePrice,
                    TotalAmount = i.Quantity * i.PurchasePrice,
                    Product = products[i.ProductId]
                }).ToList()
            };

            await _repository.ExecuteInTransactionAsync(async () =>
            {
                // Increase product stock
                foreach (var item in dto.Items)
                {
                    products[item.ProductId].StockQuantity += item.Quantity;
                }

                await _repository.AddAsync(purchase);

                await _repository.SaveChangesAsync();

                // Record initial supplier payment
                if (dto.PaidAmount > 0)
                {
                    var payment = new SupplierPayment
                    {
                        PurchaseId = purchase.PurchaseId,
                        AmountPaid = dto.PaidAmount,
                        PaymentDate = dto.PurchaseDate,
                        PaymentMethod = dto.PaymentMethod,
                        Notes = "Initial payment recorded when purchase was created."
                    };

                    await _repository.AddPaymentAsync(payment);

                    await _repository.SaveChangesAsync();
                }
            });

            return purchase;
        }

        // UPDATE PURCHASE
        public async Task<Purchase?> UpdatePurchaseAsync(
            int id, PurchaseUpdateDto dto)
        {
            var purchase =
                await _repository.GetByIdForUpdateAsync(id);

            if (purchase == null)
                return null;

            if (dto.Items == null || !dto.Items.Any())
                throw new ArgumentException(
                    "At least one product is required.");

            if (!await _repository.SupplierExistsAsync(dto.SupplierId))
                throw new ArgumentException("Invalid SupplierId.");

            if (dto.Items.Any(i =>
                i.ProductId <= 0 ||
                i.Quantity <= 0 ||
                i.PurchasePrice <= 0))
            {
                throw new ArgumentException(
                    "Invalid product, quantity or price.");
            }

            // Get recorded payment history
            decimal recordedPayments =
                await _repository.GetRecordedPaymentsTotalAsync(id);

            decimal paidAmount = recordedPayments == 0
                ? purchase.PaidAmount
                : recordedPayments;

            decimal newTotalAmount = dto.Items.Sum(
                i => i.Quantity * i.PurchasePrice);

            if (newTotalAmount < paidAmount)
                throw new InvalidOperationException(
                    "New purchase total cannot be less than the amount already paid.");

            // Preserve supplier payment history
            bool hasPayments =
                await _repository.HasPaymentsAsync(id);

            if (hasPayments && purchase.SupplierId != dto.SupplierId)
                throw new InvalidOperationException(
                    "Supplier cannot be changed because payment history already exists.");

            // Collect old and new product IDs
            var productIds = purchase.Items
                .Select(i => i.ProductId)
                .Union(dto.Items.Select(i => i.ProductId))
                .Distinct()
                .ToList();

            var products =
                await _repository.GetProductsByIdsAsync(productIds);

            if (products.Count != productIds.Count)
                throw new ArgumentException(
                    "One or more products do not exist.");

            // Old purchase quantities
            var oldQuantities = purchase.Items
                .GroupBy(i => i.ProductId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(i => i.Quantity));

            // New purchase quantities
            var newQuantities = dto.Items
                .GroupBy(i => i.ProductId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(i => i.Quantity));

            // Calculate stock differences
            var stockChanges = new Dictionary<int, int>();

            foreach (var productId in productIds)
            {
                int oldQuantity =
                    oldQuantities.GetValueOrDefault(productId, 0);

                int newQuantity =
                    newQuantities.GetValueOrDefault(productId, 0);

                stockChanges[productId] =
                    newQuantity - oldQuantity;
            }

            // Validate available stock
            foreach (var change in stockChanges)
            {
                var product = products[change.Key];

                if (product.StockQuantity + change.Value < 0)
                {
                    throw new InvalidOperationException(
                        $"Cannot update purchase. Insufficient stock for {product.ProductName}. " +
                        "Some units from the original purchase may already have been sold.");
                }
            }

            await _repository.ExecuteInTransactionAsync(async () =>
            {
                // Apply stock adjustments
                foreach (var change in stockChanges)
                {
                    products[change.Key].StockQuantity += change.Value;
                }

                // Update purchase information
                purchase.SupplierId = dto.SupplierId;
                purchase.PurchaseDate = dto.PurchaseDate;
                purchase.DueDate = dto.DueDate;
                purchase.TotalAmount = newTotalAmount;
                purchase.PaidAmount = paidAmount;

                purchase.PaymentStatus = GetPaymentStatus(
                    paidAmount, newTotalAmount);

                // Update legacy columns
                var firstItem = dto.Items.First();

                purchase.ProductId = firstItem.ProductId;
                purchase.Quantity = firstItem.Quantity;
                purchase.PurchasePrice = firstItem.PurchasePrice;

                // Replace existing purchase items
                _repository.RemovePurchaseItems(purchase.Items);

                purchase.Items.Clear();

                foreach (var item in dto.Items)
                {
                    purchase.Items.Add(new PurchaseItem
                    {
                        PurchaseId = purchase.PurchaseId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        PurchasePrice = item.PurchasePrice,
                        TotalAmount = item.Quantity * item.PurchasePrice,
                        Product = products[item.ProductId]
                    });
                }

                await _repository.SaveChangesAsync();
            });

            return purchase;
        }

        // DELETE PURCHASE
        public async Task<bool> DeletePurchaseAsync(int id)
        {
            var purchase =
                await _repository.GetByIdForUpdateAsync(id);

            if (purchase == null)
                return false;

            // Preserve payment history
            bool hasPayments =
                await _repository.HasPaymentsAsync(id);

            if (hasPayments)
                throw new InvalidOperationException(
                    "This purchase has payment history and cannot be deleted. Preserve its financial records.");

            // Calculate purchased quantities
            var quantities = purchase.Items
                .GroupBy(i => i.ProductId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(i => i.Quantity));

            var productIds = quantities.Keys.ToList();

            var products =
                await _repository.GetProductsByIdsAsync(productIds);

            if (products.Count != productIds.Count)
                throw new InvalidOperationException(
                    "One or more products associated with this purchase do not exist.");

            // Check stock before deletion
            foreach (var item in quantities)
            {
                var product = products[item.Key];

                if (product.StockQuantity < item.Value)
                {
                    throw new InvalidOperationException(
                        $"Cannot delete purchase. Insufficient stock for {product.ProductName}. " +
                        "Some purchased units may already have been sold.");
                }
            }

            await _repository.ExecuteInTransactionAsync(async () =>
            {
                // Reverse stock contribution
                foreach (var item in quantities)
                {
                    products[item.Key].StockQuantity -= item.Value;
                }

                _repository.RemovePurchaseItems(purchase.Items);

                await _repository.DeleteAsync(purchase);

                await _repository.SaveChangesAsync();
            });

            return true;
        }

        // GET PARTIAL PURCHASES
        public async Task<List<Purchase>> GetPartialPurchasesAsync()
        {
            return await _repository.GetPartialPurchasesAsync();
        }

        // GET OVERDUE PURCHASES
        public async Task<List<Purchase>> GetOverduePurchasesAsync()
        {
            return await _repository.GetOverduePurchasesAsync(
                DateTime.Today);
        }

        // GET SUPPLIER OUTSTANDING
        public async Task<(Supplier Supplier, decimal TotalOutstanding)?>
            GetSupplierOutstandingAsync(int supplierId)
        {
            var supplier =
                await _repository.GetSupplierByIdAsync(supplierId);

            if (supplier == null)
                return null;

            decimal outstanding =
                await _repository.GetSupplierOutstandingAsync(supplierId);

            return (supplier, outstanding);
        }

        // MAKE SUPPLIER PAYMENT
        public async Task<SupplierPayment?> MakePaymentAsync(
            int purchaseId, SupplierPaymentCreateDto dto)
        {
            var purchase =
                await _repository.GetByIdForUpdateAsync(purchaseId);

            if (purchase == null)
                return null;

            if (dto.AmountPaid <= 0)
                throw new ArgumentException(
                    "Payment amount must be greater than zero.");

            decimal outstandingAmount =
                purchase.TotalAmount - purchase.PaidAmount;

            if (outstandingAmount <= 0)
                throw new InvalidOperationException(
                    "This purchase is already fully paid.");

            if (dto.AmountPaid > outstandingAmount)
                throw new ArgumentException(
                    $"Payment cannot exceed outstanding amount of {outstandingAmount}.");

            var payment = new SupplierPayment
            {
                PurchaseId = purchaseId,
                AmountPaid = dto.AmountPaid,
                PaymentDate = dto.PaymentDate ?? DateTime.Now,
                PaymentMethod = dto.PaymentMethod,
                Notes = dto.Notes
            };

            await _repository.ExecuteInTransactionAsync(async () =>
            {
                purchase.PaidAmount += dto.AmountPaid;

                purchase.PaymentStatus = GetPaymentStatus(
                    purchase.PaidAmount, purchase.TotalAmount);

                await _repository.AddPaymentAsync(payment);

                await _repository.SaveChangesAsync();
            });

            return payment;
        }

        // GET PAYMENT HISTORY
        public async Task<List<SupplierPayment>?> GetPaymentHistoryAsync(
            int purchaseId)
        {
            bool exists =
                await _repository.PurchaseExistsAsync(purchaseId);

            if (!exists)
                return null;

            return await _repository.GetPaymentHistoryAsync(purchaseId);
        }
        public async Task<Supplier?> GetSupplierByIdAsync(int supplierId)
        {
            return await _repository.GetSupplierByIdAsync(supplierId);
        }
    }
}

