using System.ComponentModel.DataAnnotations.Schema;
using WebApplication1.Dtos.Comment;

namespace WebApplication1.Dtos.Stock
{
    public class StockDto
    {
        public int Id { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public decimal RealTimePrice { get; set; }
        public List<CommentDto> Comments { get; set; }
    }
    public class StockProfDto
    {
        public string Symbol { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal RealTimePrice { get; set; }
        public decimal ProfitLoss => RealTimePrice - PurchasePrice;
    }
}
