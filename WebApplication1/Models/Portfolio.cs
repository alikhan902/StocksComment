using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    [Table("Portfolios")]
    public class Portfolio
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
        public List<Stock> Stocks { get; set; } = new List<Stock>();

        public void AddStock(string symbol, decimal purchasePrice, decimal realTimePrice)
        {
            var stock = new Stock
            {
                Symbol = symbol,
                PurchasePrice = purchasePrice,
                RealTimePrice = realTimePrice,
                PortfolioId = Id
            };

            Stocks.Add(stock);
        }
    }
}
