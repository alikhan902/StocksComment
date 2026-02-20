using WebApplication1.Dtos.Comment;
using WebApplication1.Dtos.Portfolio;
using WebApplication1.Dtos.Stock;
using WebApplication1.Models;

namespace WebApplication1.Mappers
{
    public static class PortfolioMappers
    {
        public static Portfolio ToPortfolioFromCreate(this CreatePortfolioDto portfolidto)
        {
            return new Portfolio
            {
                Name = portfolidto.Name,
            };
        }
        public static ToPortfolioDto ToCreatePortfolioDto(this Portfolio portfolioModel)
        {
            return new ToPortfolioDto
            {
                Id = portfolioModel.Id,
                Name = portfolioModel.Name
            };
        }
        public static PortfolioDto ToPortfolioDto(this Portfolio portfolioModel)
        {
            return new PortfolioDto
            {
                Id = portfolioModel.Id,
                Name = portfolioModel.Name
            };
        }
        public static PortfolioDto ToPortfolioDtoAdd(this Portfolio portfolioModel)
        {
            return new PortfolioDto
            {
                Id = portfolioModel.Id,
                Name = portfolioModel.Name,
                Stocks = portfolioModel.Stocks
            .Select(s => s.ToStockDto())
            .ToList()
            };
        }
        public static PortfolioDetailDto ToDetailDto(this Portfolio portfolio)
        {
            return new PortfolioDetailDto
            {
                Id = portfolio.Id,
                Name = portfolio.Name,
                Stocks = portfolio.Stocks
                    .Select(s => s.ToStockProfDto())
                    .ToList()
            };
        }

        public static StockProfDto ToStockProfDto(this Stock stock)
        {
            return new StockProfDto
            {
                Symbol = stock.Symbol,
                PurchasePrice = stock.PurchasePrice,
                RealTimePrice = stock.RealTimePrice
            };
        }
    }
   
}