namespace ProfitGuard.Application.DTOs.Sales
{
    public class SaleResponseDto
    {
        public int SaleId { get; set; }

        public DateTime SaleDate { get; set; }

        public decimal TotalAmount { get; set; }

        public List<SaleItemResponseDto> Items { get; set; } = new();
    }

    public class SaleItemResponseDto
    {
        public int SaleItemId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = "";

        public int Quantity { get; set; }

        public decimal SellingPrice { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
