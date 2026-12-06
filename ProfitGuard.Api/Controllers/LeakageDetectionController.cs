
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProfitGuard.Application.DTOs.LeakageDetection;
using ProfitGuard.Application.Interfaces;

namespace ProfitGuard.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class LeakageDetectionController : ControllerBase
    {
        private readonly ILeakageDetectionService _service;

        public LeakageDetectionController(
            ILeakageDetectionService service)
        {
            _service = service;
        }

        // 1. Selling below cost
        [HttpGet("below-cost-sales")]
        public async Task<IActionResult> GetBelowCostSales()
        {
            var result = await _service.GetBelowCostSalesAsync();
            return Ok(result);
        }

        // 2. Duplicate expenses
        [HttpGet("duplicate-expenses")]
        public async Task<IActionResult> GetDuplicateExpenses()
        {
            var result = await _service.GetDuplicateExpensesAsync();
            return Ok(result);
        }

        // 3. Inventory discrepancy
        [HttpPut("inventory-discrepancy")]
        public async Task<IActionResult> GetInventoryDiscrepancy(
            [FromBody] InventoryCheckDto dto)
        {
            var result =
                await _service.GetInventoryDiscrepancyAsync(dto);

            if (result == null)
            {
                return NotFound(new
                {
                    Message = "Product not found."
                });
            }

            return Ok(result);
        }

        // 4. Overdue supplier payments
        [HttpGet("overdue-supplier-payments")]
        public async Task<IActionResult> GetOverdueSupplierPayments()
        {
            var result =
                await _service.GetOverdueSupplierPaymentsAsync();

            return Ok(result);
        }

        // 5. High expenses
        [HttpGet("high-expenses")]
        public async Task<IActionResult> GetHighExpenses(
            [FromQuery] decimal minimumAmount = 10000)
        {
            if (minimumAmount < 0)
            {
                return BadRequest(new
                {
                    Message = "Minimum amount cannot be negative."
                });
            }

            var result =
                await _service.GetHighExpensesAsync(minimumAmount);

            return Ok(result);
        }

        // 6. Unified leakage report
        [HttpGet("UnifiedReport")]
        public async Task<IActionResult> GetUnifiedReport(
            [FromQuery] int? year,
            [FromQuery] decimal minimumExpenseAmount = 10000)
        {
            if (year.HasValue &&
                (year.Value < 1 || year.Value > 9999))
            {
                return BadRequest(new
                {
                    Message = "Invalid year."
                });
            }

            if (minimumExpenseAmount < 0)
            {
                return BadRequest(new
                {
                    Message = "Minimum expense amount cannot be negative."
                });
            }

            var result = await _service.GetUnifiedReportAsync(
                year,
                minimumExpenseAmount);

            return Ok(result);
        }
    }
}
