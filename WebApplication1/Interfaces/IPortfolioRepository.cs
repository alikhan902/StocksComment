using WebApplication1.Models;

public interface IPortfolioRepository
{
    Task<List<Portfolio>> GetUserPortfolios(string userId);
    Task<bool> PortfolioExists(string userId, string name);
    Task<Portfolio?> GetPortfolioWithStocks(string userId, string name);
    Task AddPortfolioAsync(Portfolio portfolio);
    Task SaveAsync();
}
