
using Microsoft.AspNetCore.Mvc;
using ProfitGuard.Application.Interfaces;

namespace ProfitGuard.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfitAnalysisController : ControllerBase
    {
        private readonly IProfitAnalysisService _profitAnalysisService;

        public ProfitAnalysisController(
            IProfitAnalysisService profitAnalysisService)
        {
            _profitAnalysisService = profitAnalysisService;
        }

        // 1. Overall Profit Summary
        // GET: api/ProfitAnalysis/summary
        [HttpGet("summary")]
        public async Task<IActionResult> GetProfitSummary()
        {
            var result =
                await _profitAnalysisService.GetProfitSummaryAsync();

            return Ok(result);
        }

        // 2. Product-wise Profit
        // GET: api/ProfitAnalysis/product-profit
        [HttpGet("product-profit")]
        public async Task<IActionResult> GetProductProfit()
        {
            var result =
                await _profitAnalysisService.GetProductProfitAsync();

            return Ok(result);
        }

        // 3. Low Profit Margin Products
        // GET: api/ProfitAnalysis/low-margin?threshold=10
        [HttpGet("low-margin")]
        public async Task<IActionResult> GetLowMarginProducts(
            decimal threshold = 10)
        {
            if (threshold < 0)
            {
                return BadRequest(
                    "Threshold cannot be negative.");
            }

            var result =
                await _profitAnalysisService
                    .GetLowMarginProductsAsync(threshold);

            return Ok(result);
        }

        // 4. Date-wise Profit Summary
        // GET: api/ProfitAnalysis/DateWiseSummary
        // ?startDate=2026-11-01&endDate=2026-11-30
        [HttpGet("DateWiseSummary")]
        public async Task<IActionResult> GetDateWiseSummary(
            DateTime startDate,
            DateTime endDate)
        {
            if (endDate.Date < startDate.Date)
            {
                return BadRequest(
                    "End date cannot be earlier than start date.");
            }

            var result =
                await _profitAnalysisService.GetDateWiseSummaryAsync(
                    startDate,
                    endDate);

            return Ok(result);
        }

        // 5. Monthly Profit Summary
        // GET: api/ProfitAnalysis/MonthlySummary/2026
        [HttpGet("MonthlySummary/{year}")]
        public async Task<IActionResult> GetMonthlySummary(int year)
        {
            if (year < 1 || year > 9998)
            {
                return BadRequest("Invalid year.");
            }

            var result =
                await _profitAnalysisService.GetMonthlySummaryAsync(year);

            return Ok(result);
        }

        // 6. Profit Margin Changes
        // GET: api/ProfitAnalysis/ProfitMarginChanges/2026
        // Example: ?changeThreshold=10
        [HttpGet("ProfitMarginChanges/{year}")]
        public async Task<IActionResult> GetProfitMarginChanges(
            int year,
            decimal changeThreshold = 10)
        {
            if (year < 1 || year > 9998)
            {
                return BadRequest("Invalid year.");
            }

            if (changeThreshold <= 0)
            {
                return BadRequest(
                    "Change threshold must be greater than zero.");
            }

            var result =
                await _profitAnalysisService
                    .GetProfitMarginChangesAsync(
                        year,
                        changeThreshold);

            return Ok(result);
        }
    }
}
