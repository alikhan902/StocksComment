using WebApplication1.Dtos.Stock;

namespace WebApplication1.Dtos.Portfolio
{
    public class PortfolioDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<StockDto> Stocks { get; set; } = new();
    }
    public class ToPortfolioDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class CreatePortfolioDto
    {
        public string Name { get; set; } = string.Empty;
    }

    public class AddStocksDto
    {
        public List<string> Symbols { get; set; } = new();
    }
    public class PortfolioSummaryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal TotalPurchase { get; set; }
        public decimal TotalCurrent { get; set; }
        public decimal ProfitLoss => TotalCurrent - TotalPurchase;
    }
    public class PortfolioDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<StockProfDto> Stocks { get; set; } = new();
    }

}
