
using ProfitGuard.Application.DTOs.Supplier;
using ProfitGuard.Application.Interfaces;
using ProfitGuard.Applicationn.DTOs.Supplier;
using ProfitGuard.Domain.Entities;

namespace ProfitGuard.Application.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly ISupplierRepository _repository;

        public SupplierService(ISupplierRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<SupplierResponseDto>> GetSuppliersAsync()
        {
            var suppliers = await _repository.GetAllAsync();

            return suppliers.Select(s => new SupplierResponseDto
            {
                SupplierId = s.SupplierId,
                SupplierName = s.SupplierName,
                ContactPerson = s.ContactPerson,
                ContactNumber = s.ContactNumber,
                Email = s.Email,
                Address = s.Address
            }).ToList();
        }

        public async Task<SupplierResponseDto?> GetSupplierByIdAsync(int id)
        {
            var s = await _repository.GetByIdAsync(id);

            if (s == null)
                return null;

            return new SupplierResponseDto
            {
                SupplierId = s.SupplierId,
                SupplierName = s.SupplierName,
                ContactPerson = s.ContactPerson,
                ContactNumber = s.ContactNumber,
                Email = s.Email,
                Address = s.Address
            };
        }

        public async Task<Supplier> CreateSupplierAsync(SupplierCreatedto dto)
        {
            var supplier = new Supplier
            {
                SupplierName = dto.SupplierName,
                ContactPerson = dto.ContactPerson,
                ContactNumber = dto.ContactNumber,
                Email = dto.Email,
                Address = dto.Address
            };

            return await _repository.AddAsync(supplier);
        }

        public async Task<Supplier?> UpdateSupplierAsync(
            int id, SupplierUpdatedto dto)
        {
            var supplier = await _repository.GetByIdForUpdateAsync(id);

            if (supplier == null)
                return null;

            supplier.SupplierName = dto.SupplierName;
            supplier.ContactPerson = dto.ContactPerson;
            supplier.ContactNumber = dto.ContactNumber;
            supplier.Email = dto.Email;
            supplier.Address = dto.Address;

            await _repository.UpdateAsync(supplier);

            return supplier;
        }

        public async Task<bool> DeleteSupplierAsync(int id)
        {
            var supplier = await _repository.GetByIdForUpdateAsync(id);

            if (supplier == null)
                return false;

            await _repository.DeleteAsync(supplier);

            return true;
        }
    }
}
