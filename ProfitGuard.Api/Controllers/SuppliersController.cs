
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProfitGuard.Application.DTOs.Supplier;
using ProfitGuard.Application.Interfaces;
using ProfitGuard.Applicationn.DTOs.Supplier;

namespace ProfitGuard.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliersController : ControllerBase
    {
        private readonly ISupplierService _supplierService;

        public SuppliersController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        [HttpGet]
        public async Task<IActionResult> GetSuppliers()
        {
            var suppliers = await _supplierService.GetSuppliersAsync();
            return Ok(suppliers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSupplierById(int id)
        {
            var supplier = await _supplierService.GetSupplierByIdAsync(id);

            if (supplier == null)
                return NotFound("Supplier not found");

            return Ok(supplier);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSupplier(SupplierCreatedto dto)
        {
            var supplier = await _supplierService.CreateSupplierAsync(dto);
            return Ok(supplier);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSupplier(
            int id, SupplierUpdatedto dto)
        {
            var supplier = await _supplierService.UpdateSupplierAsync(id, dto);

            if (supplier == null)
                return NotFound("Supplier not found");

            return Ok(supplier);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            var deleted = await _supplierService.DeleteSupplierAsync(id);

            if (!deleted)
                return NotFound("Supplier not found");

            return Ok("Supplier deleted successfully");
        }
    }
}
