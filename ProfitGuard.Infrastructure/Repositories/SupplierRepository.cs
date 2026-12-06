
using Microsoft.EntityFrameworkCore;
using ProfitGuard.Application.Interfaces;
using ProfitGuard.Domain.Entities;
using ProfitGuard.Infrastructure.Data;

namespace ProfitGuard.Infrastructure.Repositories
{
    public class SupplierRepository : ISupplierRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public SupplierRepository(
            ApplicationDbContext context,
            ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<List<Supplier>> GetAllAsync()
        {
            return await _context.Suppliers
                .Where(s => s.BusinessOwnerId == _currentUser.UserId)
                .ToListAsync();
        }

        public async Task<Supplier?> GetByIdAsync(int id)
        {
            return await _context.Suppliers
                .FirstOrDefaultAsync(s =>
                    s.SupplierId == id &&
                    s.BusinessOwnerId == _currentUser.UserId);
        }

        public async Task<Supplier?> GetByIdForUpdateAsync(int id)
        {
            return await _context.Suppliers
                .FirstOrDefaultAsync(s =>
                    s.SupplierId == id &&
                    s.BusinessOwnerId == _currentUser.UserId);
        }

        public async Task<Supplier> AddAsync(Supplier supplier)
        {
            supplier.BusinessOwnerId = _currentUser.UserId;

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();

            return supplier;
        }

        public async Task UpdateAsync(Supplier supplier)
        {
            var existingSupplier = await _context.Suppliers
                .FirstOrDefaultAsync(s =>
                    s.SupplierId == supplier.SupplierId &&
                    s.BusinessOwnerId == _currentUser.UserId);

            if (existingSupplier == null)
                throw new KeyNotFoundException("Supplier not found.");

            existingSupplier.SupplierName = supplier.SupplierName;
            existingSupplier.ContactPerson = supplier.ContactPerson;
            existingSupplier.ContactNumber = supplier.ContactNumber;
            existingSupplier.Email = supplier.Email;
            existingSupplier.Address = supplier.Address;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Supplier supplier)
        {
            var existingSupplier = await _context.Suppliers
                .FirstOrDefaultAsync(s =>
                    s.SupplierId == supplier.SupplierId &&
                    s.BusinessOwnerId == _currentUser.UserId);

            if (existingSupplier == null)
                throw new KeyNotFoundException("Supplier not found.");

            _context.Suppliers.Remove(existingSupplier);
            await _context.SaveChangesAsync();
        }
    }
}
