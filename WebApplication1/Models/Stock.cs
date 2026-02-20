using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    [Table("Stocks")]
    public class Stock
    {
        public int Id { get; set; }
        public string Symbol { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PurchasePrice { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal RealTimePrice { get; set; }
        public List<Comment> Comments { get; set; } = new List<Comment>();

        public Portfolio? Portfolio { get; set; }
        public int PortfolioId { get; set; }
    }
}
