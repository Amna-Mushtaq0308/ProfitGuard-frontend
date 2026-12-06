
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProfitGuard.Application.DTOs.Purchase;
using ProfitGuard.Application.DTOs.Supplier;
using ProfitGuard.Application.Interfaces;
using ProfitGuard.Domain.Entities;

namespace ProfitGuard.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PurchasesController : ControllerBase
    {
        private readonly IPurchaseService _purchaseService;

        public PurchasesController(IPurchaseService purchaseService)
        {
            _purchaseService = purchaseService;
        }

        // Helper: Convert Purchase into Response DTO
        private async Task<PurchaseResponseDto> MapPurchaseResponse(
            Purchase purchase)
        {
            var supplier = await _purchaseService.GetSupplierByIdAsync(
                purchase.SupplierId);

            return new PurchaseResponseDto
            {
                PurchaseId = purchase.PurchaseId,
                SupplierId = purchase.SupplierId,
                SupplierName = supplier?.SupplierName ?? "",
                PurchaseDate = purchase.PurchaseDate,
                TotalAmount = purchase.TotalAmount,
                PaidAmount = purchase.PaidAmount,
                OutstandingAmount =
                    purchase.TotalAmount - purchase.PaidAmount,
                DueDate = purchase.DueDate,
                PaymentStatus = purchase.PaymentStatus,

                Items = purchase.Items.Select(i =>
                    new PurchaseItemResponseDto
                    {
                        PurchaseItemId = i.PurchaseItemId,
                        ProductId = i.ProductId,
                        ProductName = i.Product?.ProductName ?? "",
                        Quantity = i.Quantity,
                        PurchasePrice = i.PurchasePrice,
                        TotalAmount = i.TotalAmount
                    }).ToList()
            };
        }

        // GET: api/Purchases
        [HttpGet]
        public async Task<IActionResult> GetPurchases()
        {
            var purchases = await _purchaseService.GetPurchasesAsync();

            var result = new List<PurchaseResponseDto>();

            foreach (var purchase in purchases)
            {
                result.Add(await MapPurchaseResponse(purchase));
            }

            return Ok(result);
        }

        // GET: api/Purchases/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPurchaseById(int id)
        {
            var purchase =
                await _purchaseService.GetPurchaseByIdAsync(id);

            if (purchase == null)
                return NotFound("Purchase not found.");

            return Ok(await MapPurchaseResponse(purchase));
        }

        // POST: api/Purchases
        [HttpPost]
        public async Task<IActionResult> CreatePurchase(
            PurchaseCreateDto dto)
        {
            try
            {
                var purchase =
                    await _purchaseService.CreatePurchaseAsync(dto);

                return Ok(new
                {
                    Message = "Purchase created successfully.",
                    PurchaseId = purchase.PurchaseId,
                    TotalAmount = purchase.TotalAmount,
                    PaidAmount = purchase.PaidAmount,
                    OutstandingAmount =
                        purchase.TotalAmount - purchase.PaidAmount,
                    PaymentStatus = purchase.PaymentStatus
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Purchases/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePurchase(
            int id, PurchaseUpdateDto dto)
        {
            try
            {
                var purchase =
                    await _purchaseService.UpdatePurchaseAsync(id, dto);

                if (purchase == null)
                    return NotFound("Purchase not found.");

                return Ok(new
                {
                    Message = "Purchase updated successfully.",
                    PurchaseId = purchase.PurchaseId,
                    TotalAmount = purchase.TotalAmount,
                    PaidAmount = purchase.PaidAmount,
                    OutstandingAmount =
                        purchase.TotalAmount - purchase.PaidAmount,
                    PaymentStatus = purchase.PaymentStatus
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        // DELETE: api/Purchases/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePurchase(int id)
        {
            try
            {
                var deleted =
                    await _purchaseService.DeletePurchaseAsync(id);

                if (!deleted)
                    return NotFound("Purchase not found.");

                return Ok(new
                {
                    Message = "Purchase deleted successfully.",
                    StockUpdated = true
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        // GET: api/Purchases/Partial
        [HttpGet("Partial")]
        public async Task<IActionResult> GetPartialPurchases()
        {
            var purchases =
                await _purchaseService.GetPartialPurchasesAsync();

            var result = purchases.Select(p => new
            {
                p.PurchaseId,
                p.SupplierId,
                p.TotalAmount,
                p.PaidAmount,
                OutstandingAmount = p.TotalAmount - p.PaidAmount,
                p.DueDate,
                p.PaymentStatus,

                Items = p.Items.Select(i => new
                {
                    i.ProductId,
                    i.Quantity,
                    i.PurchasePrice,
                    i.TotalAmount
                }).ToList()
            }).ToList();

            return Ok(result);
        }

        // GET: api/Purchases/Overdue
        [HttpGet("Overdue")]
        public async Task<IActionResult> GetOverduePurchases()
        {
            var purchases =
                await _purchaseService.GetOverduePurchasesAsync();

            var result = purchases.Select(p => new
            {
                p.PurchaseId,
                p.SupplierId,
                p.TotalAmount,
                p.PaidAmount,
                OutstandingAmount = p.TotalAmount - p.PaidAmount,
                p.DueDate,
                p.PaymentStatus,

                Items = p.Items.Select(i => new
                {
                    i.ProductId,
                    i.Quantity,
                    i.PurchasePrice,
                    i.TotalAmount
                }).ToList()
            }).ToList();

            return Ok(result);
        }

        // GET: api/Purchases/SupplierOutstanding/1
        [HttpGet("SupplierOutstanding/{supplierId}")]
        public async Task<IActionResult> GetSupplierOutstanding(
            int supplierId)
        {
            var result =
                await _purchaseService.GetSupplierOutstandingAsync(
                    supplierId);

            if (result == null)
                return NotFound("Supplier not found.");

            return Ok(new
            {
                SupplierId = result.Value.Supplier.SupplierId,
                SupplierName = result.Value.Supplier.SupplierName,
                TotalOutstanding = result.Value.TotalOutstanding
            });
        }

        // POST: api/Purchases/MakePayment/1
        [HttpPost("MakePayment/{purchaseId}")]
        public async Task<IActionResult> MakePayment(
            int purchaseId, SupplierPaymentCreateDto dto)
        {
            try
            {
                var payment =
                    await _purchaseService.MakePaymentAsync(
                        purchaseId, dto);

                if (payment == null)
                    return NotFound("Purchase not found.");

                var purchase =
                    await _purchaseService.GetPurchaseByIdAsync(purchaseId);

                return Ok(new
                {
                    Message = "Supplier payment recorded successfully.",
                    PurchaseId = purchase!.PurchaseId,
                    PaymentId = payment.SupplierPaymentId,
                    PaymentAmount = payment.AmountPaid,
                    TotalAmount = purchase.TotalAmount,
                    TotalPaid = purchase.PaidAmount,
                    OutstandingAmount =
                        purchase.TotalAmount - purchase.PaidAmount,
                    PaymentStatus = purchase.PaymentStatus
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        // GET: api/Purchases/PaymentHistory/1
        [HttpGet("PaymentHistory/{purchaseId}")]
        public async Task<IActionResult> GetPaymentHistory(
            int purchaseId)
        {
            var payments =
                await _purchaseService.GetPaymentHistoryAsync(purchaseId);

            if (payments == null)
                return NotFound("Purchase not found.");

            var result = payments.Select(p => new
            {
                p.SupplierPaymentId,
                p.PurchaseId,
                p.AmountPaid,
                p.PaymentDate,
                p.PaymentMethod,
                p.Notes
            }).ToList();

            return Ok(result);
        }
    }
}
