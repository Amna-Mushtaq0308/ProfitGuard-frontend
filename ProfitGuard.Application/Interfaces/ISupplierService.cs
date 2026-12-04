
using ProfitGuard.Application.DTOs.Supplier;
using ProfitGuard.Applicationn.DTOs.Supplier;
using ProfitGuard.Domain.Entities;

namespace ProfitGuard.Application.Interfaces
{
    public interface ISupplierService
    {
        Task<List<SupplierResponseDto>> GetSuppliersAsync();

        Task<SupplierResponseDto?> GetSupplierByIdAsync(int id);

        Task<Supplier> CreateSupplierAsync(SupplierCreatedto dto);

        Task<Supplier?> UpdateSupplierAsync(int id, SupplierUpdatedto dto);

        Task<bool> DeleteSupplierAsync(int id);
    }
}
