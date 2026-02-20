using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Interfaces;
using WebApplication1.Models;

public class PortfolioRepository : IPortfolioRepository
{
    private readonly ApplicationDBContext _context;

    public PortfolioRepository(ApplicationDBContext context)
    {
        _context = context;
    }

    public async Task<bool> PortfolioExists(string userId, string name)
    {
        return await _context.Portfolios
            .AnyAsync(p => p.AppUserId == userId && p.Name == name);
    }

    public async Task<Portfolio?> GetPortfolioWithStocks(string userId, string name)
    {
        return await _context.Portfolios
            .Include(p => p.Stocks)
            .FirstOrDefaultAsync(p => p.AppUserId == userId && p.Name == name);
    }

    public async Task AddPortfolioAsync(Portfolio portfolio)
    {
        await _context.Portfolios.AddAsync(portfolio);
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
    public async Task<List<Portfolio>> GetUserPortfolios(string userId)
    {
        return await _context.Portfolios
            .Include(p => p.Stocks)
            .Where(p => p.AppUserId == userId)
            .ToListAsync();
    }
}
