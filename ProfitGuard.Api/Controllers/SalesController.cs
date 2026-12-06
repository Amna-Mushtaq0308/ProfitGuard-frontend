
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProfitGuard.Application.DTOs.Sales;
using ProfitGuard.Application.Interfaces;
using ProfitGuard.Domain.Entities;

namespace ProfitGuard.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly ISaleService _saleService;

        public SalesController(ISaleService saleService)
        {
            _saleService = saleService;
        }

        // MAP SALE RESPONSE
        private SaleResponseDto MapSaleResponse(Sale sale)
        {
            return new SaleResponseDto
            {
                SaleId = sale.SaleId,
                SaleDate = sale.SaleDate,
                TotalAmount = sale.TotalAmount,

                Items = sale.Items.Select(i =>
                    new SaleItemResponseDto
                    {
                        SaleItemId = i.SaleItemId,
                        ProductId = i.ProductId,
                        ProductName = i.Product?.ProductName ?? "",
                        Quantity = i.Quantity,
                        SellingPrice = i.SellingPrice,
                        TotalAmount = i.TotalAmount
                    }).ToList()
            };
        }

        // GET ALL SALES
        [HttpGet]
        public async Task<IActionResult> GetSales()
        {
            var sales = await _saleService.GetSalesAsync();
            return Ok(sales.Select(MapSaleResponse).ToList());
        }

        // GET SALE BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSale(int id)
        {
            var sale = await _saleService.GetSaleByIdAsync(id);

            if (sale == null)
                return NotFound("Sale not found.");

            return Ok(MapSaleResponse(sale));
        }

        // CREATE SALE
        [HttpPost]
        public async Task<IActionResult> CreateSale(SaleCreateDto dto)
        {
            try
            {
                var sale = await _saleService.CreateSaleAsync(dto);

                return CreatedAtAction(
                    nameof(GetSale),
                    new { id = sale.SaleId },
                    MapSaleResponse(sale));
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

        // UPDATE SALE
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSale(
            int id, SaleUpdateDto dto)
        {
            try
            {
                var sale = await _saleService.UpdateSaleAsync(id, dto);

                if (sale == null)
                    return NotFound("Sale not found.");

                return Ok(MapSaleResponse(sale));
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

        // DELETE SALE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSale(int id)
        {
            try
            {
                var deleted = await _saleService.DeleteSaleAsync(id);

                if (!deleted)
                    return NotFound("Sale not found.");

                return Ok(
                    "Sale deleted successfully and stock restored.");
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }
    }
}
