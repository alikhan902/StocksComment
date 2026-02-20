using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Dtos.Stock
{
    public class CreateStockRequestDto
    {
        [Required]
        [MaxLength(10, ErrorMessage = "Symbol cannot be over 10 over char")]
        public string Symbol { get; set; } = string.Empty;
        [Required]
        [Range(1, 10000000)]
        public decimal PurchasePrice { get; set; }
        [Required]
        [Range(1, 10000000)]
        public decimal RealTimePrice { get; set; }
    }
}
