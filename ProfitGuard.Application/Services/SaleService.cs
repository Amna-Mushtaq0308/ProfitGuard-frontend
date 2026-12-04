using ProfitGuard.Application.DTOs.Sales;
using ProfitGuard.Application.Interfaces;
using ProfitGuard.Domain.Entities;

namespace ProfitGuard.Application.Services
{
    public class SaleService : ISaleService
    {
        private readonly ISaleRepository _repository;

        public SaleService(ISaleRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Sale>> GetSalesAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Sale?> GetSaleByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Sale> CreateSaleAsync(SaleCreateDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
                throw new ArgumentException(
                    "At least one product is required.");

            var sale = new Sale
            {
                SaleDate = dto.SaleDate,
                StockDeducted = true,

                Items = dto.Items.Select(i => new SaleItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    SellingPrice = i.SellingPrice,
                    TotalAmount = i.Quantity * i.SellingPrice
                }).ToList()
            };

            return await _repository.CreateAsync(sale);
        }

        public async Task<Sale?> UpdateSaleAsync(
            int id, SaleUpdateDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
                throw new ArgumentException(
                    "At least one product is required.");

            var sale = new Sale
            {
                SaleDate = dto.SaleDate,

                Items = dto.Items.Select(i => new SaleItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    SellingPrice = i.SellingPrice,
                    TotalAmount = i.Quantity * i.SellingPrice
                }).ToList()
            };

            return await _repository.UpdateAsync(id, sale);
        }

        public async Task<bool> DeleteSaleAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}