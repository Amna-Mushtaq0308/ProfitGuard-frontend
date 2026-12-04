
using ProfitGuard.Application.DTOs.ProfitAnalysis;
using ProfitGuard.Application.Interfaces;

namespace ProfitGuard.Application.Services
{
    public class ProfitAnalysisService : IProfitAnalysisService
    {
        private readonly IProfitAnalysisRepository _repository;

        public ProfitAnalysisService(
            IProfitAnalysisRepository repository)
        {
            _repository = repository;
        }

        // 1. Overall Profit Summary
        public async Task<ProfitSummaryDto> GetProfitSummaryAsync()
        {
            var totalRevenue =
                await _repository.GetTotalRevenueAsync();

            var salesData =
                await _repository.GetSalesDataAsync();

            var totalCOGS = salesData.Sum(x => x.Cost);

            var totalExpensesData =
                await _repository.GetExpenseDataAsync();

            var totalExpenses =
                totalExpensesData.Sum(x => x.Amount);

            var grossProfit = totalRevenue - totalCOGS;

            var netProfit = grossProfit - totalExpenses;

            return new ProfitSummaryDto
            {
                TotalSalesRevenue = totalRevenue,
                CostOfGoodsSold = totalCOGS,
                GrossProfit = grossProfit,
                TotalOperationalExpenses = totalExpenses,
                NetProfit = netProfit,

                GrossProfitMargin = totalRevenue > 0
                    ? (grossProfit / totalRevenue) * 100
                    : 0,

                NetProfitMargin = totalRevenue > 0
                    ? (netProfit / totalRevenue) * 100
                    : 0
            };
        }

        // 2. Product-wise Profit
        public async Task<List<ProductProfitDto>> GetProductProfitAsync()
        {
            var salesData =
                await _repository.GetSalesDataAsync();

            return salesData
                .GroupBy(x => new
                {
                    x.ProductId,
                    x.ProductName
                })
                .Select(g =>
                {
                    decimal revenue = g.Sum(x => x.Revenue);
                    decimal cost = g.Sum(x => x.Cost);

                    decimal grossProfit = revenue - cost;

                    return new ProductProfitDto
                    {
                        ProductId = g.Key.ProductId,
                        ProductName = g.Key.ProductName,

                        QuantitySold = g.Sum(x => x.Quantity),

                        TotalRevenue = revenue,
                        TotalCost = cost,

                        GrossProfit = grossProfit,

                        ProfitMargin = revenue > 0
                            ? (grossProfit / revenue) * 100
                            : 0
                    };
                })
                .ToList();
        }

        // 3. Low Profit Margin Products
        public async Task<List<LowMarginProductDto>>
            GetLowMarginProductsAsync(decimal threshold)
        {
            var products =
                await _repository.GetAllProductsAsync();

            return products
                .Where(p => p.SellingPrice > 0)
                .Select(p => new LowMarginProductDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,

                    SellingPrice = p.SellingPrice,
                    PurchasePrice = p.PurchasePrice,

                    ProfitMargin =
                        ((p.SellingPrice - p.PurchasePrice)
                        / p.SellingPrice) * 100
                })
                .Where(p => p.ProfitMargin < threshold)
                .ToList();
        }

        // 4. Date-wise Profit Summary
        public async Task<object> GetDateWiseSummaryAsync(
            DateTime startDate,
            DateTime endDate)
        {
            DateTime fromDate = startDate.Date;
            DateTime toDate = endDate.Date.AddDays(1);

            decimal revenue =
                await _repository.GetTotalRevenueAsync(
                    fromDate, toDate);

            var salesData =
                await _repository.GetSalesDataAsync(
                    fromDate, toDate);

            var expenseData =
                await _repository.GetExpenseDataAsync(
                    fromDate, toDate);

            decimal cogs = salesData.Sum(x => x.Cost);

            decimal expenses = expenseData.Sum(x => x.Amount);

            decimal grossProfit = revenue - cogs;

            decimal netProfit = grossProfit - expenses;

            decimal profitMargin = revenue > 0
                ? (netProfit / revenue) * 100
                : 0;

            return new
            {
                StartDate = fromDate,
                EndDate = endDate.Date,

                TotalRevenue = revenue,
                TotalCOGS = cogs,
                GrossProfit = grossProfit,
                TotalExpenses = expenses,
                NetProfit = netProfit,

                ProfitMargin = Math.Round(profitMargin, 2)
            };
        }

        // 5. Monthly Profit Summary
        public async Task<object> GetMonthlySummaryAsync(int year)
        {
            DateTime startDate = new DateTime(year, 1, 1);
            DateTime endDate = startDate.AddYears(1);

            var salesData =
                await _repository.GetSalesDataAsync(
                    startDate, endDate);

            var expenseData =
                await _repository.GetExpenseDataAsync(
                    startDate, endDate);

            var monthlyReports = Enumerable.Range(1, 12)
                .Select(month =>
                {
                    decimal revenue = salesData
                        .Where(s => s.Month == month)
                        .Sum(s => s.Revenue);

                    decimal cogs = salesData
                        .Where(s => s.Month == month)
                        .Sum(s => s.Cost);

                    decimal expenses = expenseData
                        .Where(e => e.Month == month)
                        .Sum(e => e.Amount);

                    decimal grossProfit = revenue - cogs;

                    decimal netProfit = grossProfit - expenses;

                    decimal profitMargin = revenue > 0
                        ? (netProfit / revenue) * 100
                        : 0;

                    return new
                    {
                        Month = month,

                        MonthName = new DateTime(year, month, 1)
                            .ToString("MMMM"),

                        TotalRevenue = revenue,
                        TotalCOGS = cogs,
                        GrossProfit = grossProfit,
                        TotalExpenses = expenses,
                        NetProfit = netProfit,

                        ProfitMargin = Math.Round(
                            profitMargin, 2)
                    };
                })
                .ToList();

            decimal totalRevenue =
                monthlyReports.Sum(m => m.TotalRevenue);

            decimal totalCOGS =
                monthlyReports.Sum(m => m.TotalCOGS);

            decimal totalExpenses =
                monthlyReports.Sum(m => m.TotalExpenses);

            decimal totalGrossProfit =
                totalRevenue - totalCOGS;

            decimal totalNetProfit =
                totalGrossProfit - totalExpenses;

            decimal annualProfitMargin = totalRevenue > 0
                ? (totalNetProfit / totalRevenue) * 100
                : 0;

            return new
            {
                Year = year,

                AnnualSummary = new
                {
                    TotalRevenue = totalRevenue,
                    TotalCOGS = totalCOGS,
                    GrossProfit = totalGrossProfit,
                    TotalExpenses = totalExpenses,
                    NetProfit = totalNetProfit,

                    ProfitMargin = Math.Round(
                        annualProfitMargin, 2)
                },

                MonthlyReports = monthlyReports
            };
        }

        // 6. Profit Margin Changes
        public async Task<object> GetProfitMarginChangesAsync(
            int year,
            decimal changeThreshold)
        {
            DateTime startDate = new DateTime(year, 1, 1);
            DateTime endDate = startDate.AddYears(1);

            var salesData =
                await _repository.GetSalesDataAsync(
                    startDate, endDate);

            var expenseData =
                await _repository.GetExpenseDataAsync(
                    startDate, endDate);

            var monthlyData = Enumerable.Range(1, 12)
                .Select(month =>
                {
                    decimal revenue = salesData
                        .Where(s => s.Month == month)
                        .Sum(s => s.Revenue);

                    decimal cogs = salesData
                        .Where(s => s.Month == month)
                        .Sum(s => s.Cost);

                    decimal expenses = expenseData
                        .Where(e => e.Month == month)
                        .Sum(e => e.Amount);

                    decimal grossProfit = revenue - cogs;

                    decimal netProfit = grossProfit - expenses;

                    decimal profitMargin = revenue > 0
                        ? (netProfit / revenue) * 100
                        : 0;

                    return new
                    {
                        Month = month,

                        MonthName = new DateTime(year, month, 1)
                            .ToString("MMMM"),

                        Revenue = revenue,
                        COGS = cogs,
                        Expenses = expenses,
                        NetProfit = netProfit,

                        ProfitMargin = Math.Round(
                            profitMargin, 2)
                    };
                })
                .ToList();

            var findings = new List<object>();

            for (int i = 1; i < monthlyData.Count; i++)
            {
                var previousMonth = monthlyData[i - 1];
                var currentMonth = monthlyData[i];

                if (previousMonth.Revenue <= 0 ||
                    currentMonth.Revenue <= 0)
                {
                    continue;
                }

                decimal marginChange =
                    currentMonth.ProfitMargin -
                    previousMonth.ProfitMargin;

                if (Math.Abs(marginChange) >= changeThreshold)
                {
                    findings.Add(new
                    {
                        PreviousMonth = previousMonth.MonthName,
                        CurrentMonth = currentMonth.MonthName,

                        PreviousProfitMargin =
                            previousMonth.ProfitMargin,

                        CurrentProfitMargin =
                            currentMonth.ProfitMargin,

                        MarginChange = Math.Round(
                            marginChange, 2),

                        ChangeType = marginChange < 0
                            ? "Profit Margin Decreased"
                            : "Profit Margin Increased",

                        Severity = Math.Abs(marginChange) >=
                                   changeThreshold * 2
                            ? "High"
                            : "Medium",

                        FindingType =
                            "Unusual Profit Margin Change",

                        Recommendation = marginChange < 0
                            ? "Investigate increased costs, reduced selling prices, and unusual expenses."
                            : "Review the reasons behind the profit margin increase and verify the financial records."
                    });
                }
            }

            return new
            {
                Year = year,
                ChangeThreshold = changeThreshold,
                TotalFindings = findings.Count,
                Findings = findings
            };
        }
    }
}
