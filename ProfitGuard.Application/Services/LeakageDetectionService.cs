
using ProfitGuard.Application.DTOs.LeakageDetection;
using ProfitGuard.Application.Interfaces;

namespace ProfitGuard.Application.Services
{
    public class LeakageDetectionService : ILeakageDetectionService
    {
        private readonly ILeakageDetectionRepository _repository;

        public LeakageDetectionService(
            ILeakageDetectionRepository repository)
        {
            _repository = repository;
        }

        // 1. Selling below cost
        public async Task<object> GetBelowCostSalesAsync()
        {
            var sales = await _repository.GetSalesDataAsync();

            var findings = sales
                .Where(x => x.SellingPrice < x.PurchasePrice)
                .Select(x => new
                {
                    x.SaleId,
                    x.SaleDate,
                    x.ProductId,
                    x.ProductName,
                    x.Quantity,
                    x.PurchasePrice,
                    x.SellingPrice,
                    x.TotalAmount,
                    x.TotalCost,

                    EstimatedLoss =
                        (x.PurchasePrice - x.SellingPrice) *
                        x.Quantity,

                    Severity = "High",

                    Recommendation =
                        "Review the selling price and ensure it covers product cost."
                })
                .ToList();

            return new
            {
                TotalFindings = findings.Count,
                TotalEstimatedLoss = findings.Sum(x => x.EstimatedLoss),
                Findings = findings
            };
        }

        // 2. Duplicate expenses
        public async Task<object> GetDuplicateExpensesAsync()
        {
            var expenses = await _repository.GetExpensesAsync();

            var findings = expenses
                .GroupBy(x => new
                {
                    x.ExpenseTitle,
                    x.ExpenseCategory,
                    x.Amount,
                    ExpenseDate = x.ExpenseDate.Date
                })
                .Where(g => g.Count() > 1)
                .Select(g => new
                {
                    g.Key.ExpenseTitle,
                    g.Key.ExpenseCategory,
                    g.Key.Amount,
                    g.Key.ExpenseDate,

                    DuplicateCount = g.Count(),

                    EstimatedLoss =
                        g.Key.Amount * (g.Count() - 1),

                    Severity = "Medium",

                    Recommendation =
                        "Verify these expenses to ensure they were not recorded more than once."
                })
                .ToList();

            return new
            {
                TotalDuplicateGroups = findings.Count,
                TotalEstimatedLoss = findings.Sum(x => x.EstimatedLoss),
                Findings = findings
            };
        }

        // 3. Inventory discrepancy
        public async Task<object?> GetInventoryDiscrepancyAsync(
            InventoryCheckDto dto)
        {
            var product = await _repository.GetProductByIdAsync(
                dto.ProductId);

            if (product == null)
                return null;

            int difference =
                product.StockQuantity - dto.ActualQuantity;

            decimal estimatedLoss =
                difference > 0
                ? difference * product.PurchasePrice
                : 0;

            return new
            {
                product.ProductId,
                product.ProductName,

                SystemQuantity = product.StockQuantity,

                ActualQuantity = dto.ActualQuantity,

                Difference = difference,

                HasDiscrepancy = difference != 0,

                EstimatedLoss = estimatedLoss,

                Severity = difference > 0 ? "High" : "Low",

                Recommendation = difference > 0
                    ? "Investigate missing inventory and verify stock records."
                    : difference < 0
                        ? "Update inventory records after verifying the physical stock."
                        : "Inventory records match."
            };
        }

        // 4. Overdue supplier payments
        public async Task<object> GetOverdueSupplierPaymentsAsync()
        {
            var purchases =
                await _repository.GetOverduePurchasesAsync(
                    DateTime.Today);

            var findings = purchases.Select(x => new
            {
                x.PurchaseId,
                x.SupplierId,
                x.PurchaseDate,
                x.DueDate,
                x.TotalAmount,
                x.PaidAmount,

                OutstandingAmount =
                    x.TotalAmount - x.PaidAmount,

                DaysOverdue =
                    (DateTime.Today - x.DueDate!.Value.Date).Days,

                x.PaymentStatus,

                Severity = "Medium",

                Recommendation =
                    "Review the outstanding supplier payment and arrange settlement."
            }).ToList();

            return new
            {
                TotalOverduePurchases = findings.Count,

                TotalOutstandingAmount =
                    findings.Sum(x => x.OutstandingAmount),

                Findings = findings
            };
        }

        // 5. High expenses
        public async Task<object> GetHighExpensesAsync(
            decimal minimumAmount)
        {
            var expenses = await _repository.GetExpensesAsync();

            var findings = expenses
                .Where(x => x.Amount >= minimumAmount)
                .OrderByDescending(x => x.Amount)
                .Select(x => new
                {
                    x.ExpenseId,
                    x.ExpenseTitle,
                    x.ExpenseCategory,
                    x.Amount,
                    x.ExpenseDate,
                    x.Description,

                    Severity = "Medium",

                    Recommendation =
                        "Review this expense and verify that it is justified."
                })
                .ToList();

            return new
            {
                MinimumAmount = minimumAmount,
                TotalHighExpenses = findings.Count,
                TotalAmount = findings.Sum(x => x.Amount),
                Findings = findings
            };
        }

        // 6. Unified leakage report
        public async Task<object> GetUnifiedReportAsync(
            int? year,
            decimal minimumExpenseAmount)
        {
            DateTime? startDate = year.HasValue
                ? new DateTime(year.Value, 1, 1)
                : null;

            DateTime? endDate = year.HasValue
                ? new DateTime(year.Value, 12, 31)
                : null;

            var sales = await _repository.GetSalesDataAsync(
                startDate, endDate);

            var expenses = await _repository.GetExpensesAsync(
                startDate, endDate);

            var purchases =
                await _repository.GetOverduePurchasesAsync(
                    DateTime.Today);

            var belowCostSales = sales
                .Where(x => x.SellingPrice < x.PurchasePrice)
                .ToList();

            var duplicateExpenses = expenses
                .GroupBy(x => new
                {
                    x.ExpenseTitle,
                    x.ExpenseCategory,
                    x.Amount,
                    Date = x.ExpenseDate.Date
                })
                .Where(g => g.Count() > 1)
                .ToList();

            var highExpenses = expenses
                .Where(x => x.Amount >= minimumExpenseAmount)
                .ToList();

            decimal belowCostLoss = belowCostSales.Sum(x =>
                (x.PurchasePrice - x.SellingPrice) * x.Quantity);

            decimal duplicateExpenseLoss = duplicateExpenses.Sum(g =>
                g.Key.Amount * (g.Count() - 1));

            decimal overdueAmount = purchases.Sum(x =>
                x.TotalAmount - x.PaidAmount);

            var findings = new List<object>();

            foreach (var sale in belowCostSales)
            {
                findings.Add(new
                {
                    FindingType = "Selling Below Cost",
                    Description =
                        $"{sale.ProductName} was sold below its purchase cost.",
                    EstimatedLoss =
                        (sale.PurchasePrice - sale.SellingPrice) *
                        sale.Quantity,
                    Severity = "High"
                });
            }

            foreach (var expense in duplicateExpenses)
            {
                findings.Add(new
                {
                    FindingType = "Duplicate Expense",
                    Description =
                        $"Duplicate expense: {expense.Key.ExpenseTitle}",
                    EstimatedLoss =
                        expense.Key.Amount * (expense.Count() - 1),
                    Severity = "Medium"
                });
            }

            foreach (var expense in highExpenses)
            {
                findings.Add(new
                {
                    FindingType = "High Expense",
                    Description =
                        $"High expense: {expense.ExpenseTitle}",
                    EstimatedLoss = expense.Amount,
                    Severity = "Medium"
                });
            }

            foreach (var purchase in purchases)
            {
                findings.Add(new
                {
                    FindingType = "Overdue Supplier Payment",
                    Description =
                        $"Purchase ID {purchase.PurchaseId} has an outstanding payment.",
                    EstimatedLoss =
                        purchase.TotalAmount - purchase.PaidAmount,
                    Severity = "Medium"
                });
            }

            return new
            {
                Year = year,

                TotalSalesRevenue =
                    sales.Sum(x => x.TotalAmount),

                TotalCostOfGoodsSold =
                    sales.Sum(x => x.TotalCost),

                GrossProfit =
                    sales.Sum(x => x.Profit),

                TotalExpenses =
                    expenses.Sum(x => x.Amount),

                BelowCostSalesCount = belowCostSales.Count,

                DuplicateExpenseGroupsCount =
                    duplicateExpenses.Count,

                HighExpensesCount = highExpenses.Count,

                OverduePurchasesCount = purchases.Count,

                BelowCostEstimatedLoss = belowCostLoss,

                DuplicateExpenseEstimatedLoss =
                    duplicateExpenseLoss,

                OverdueSupplierAmount = overdueAmount,

                TotalEstimatedLeakage =
                    belowCostLoss +
                    duplicateExpenseLoss +
                    overdueAmount,

                TotalFindings = findings.Count,

                Findings = findings
            };
        }
    }
}
