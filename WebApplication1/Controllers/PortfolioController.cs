using AutoMapper;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Dtos.Portfolio;
using WebApplication1.Dtos.Stock;
using WebApplication1.Extensions;
using WebApplication1.Interfaces;
using WebApplication1.Mappers;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase
    {
        private readonly IPortfolioRepository _portfolioRepo;
        private readonly IStockAPIService _stockService;
        private readonly UserManager<AppUser> _userManager;

        public PortfolioController(
            UserManager<AppUser> userManager, IPortfolioRepository portfolioRepo, IStockAPIService stockService)
        {
            _portfolioRepo = portfolioRepo;
            _stockService = stockService;
            _userManager = userManager;
        }

        [HttpPost("Create")]
        [Authorize]
        public async Task<IActionResult> CreatePortfolio([FromBody] CreatePortfolioDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Portfolio name cannot be empty");

            var user = await _userManager.FindByNameAsync(User.GetUsername());
            var userId = user?.Id;

            if (await _portfolioRepo.PortfolioExists(userId, dto.Name))
                return BadRequest("Portfolio name already exists for this user");

            var portfolio = dto.ToPortfolioFromCreate();
            portfolio.AppUserId = userId;

            await _portfolioRepo.AddPortfolioAsync(portfolio);
            await _portfolioRepo.SaveAsync();

            return Ok(portfolio.ToCreatePortfolioDto());
        }



        [HttpPost("AddStock")]
        [Authorize]
        public async Task<IActionResult> AddStock([FromQuery] string portfolioName,[FromBody] AddStocksDto dto)
        {
            if (dto.Symbols == null || dto.Symbols.Count == 0)
                return BadRequest("No symbols provided");

            var user = await _userManager.FindByNameAsync(User.GetUsername());
            var userId = user?.Id;
            var userBalance = user?.Balance;

            decimal stocksSum = 0;

            var portfolio = await _portfolioRepo.GetPortfolioWithStocks(userId, portfolioName);

            if (portfolio == null)
                return NotFound("Portfolio not found");

            foreach (var symbol in dto.Symbols)
            {
                var stockData = await _stockService.GetStockData(symbol);
                if (stockData == null)
                    continue;
                stocksSum += stockData.Value.realTimePrice;
                portfolio.AddStock(symbol, stockData.Value.purchasePrice, stockData.Value.realTimePrice);
            }
            if (stocksSum > userBalance) return BadRequest("Insufficient balance");
            user.Balance -= stocksSum;

            await _userManager.UpdateAsync(user);
            await _portfolioRepo.SaveAsync();

            return Ok(portfolio.ToPortfolioDtoAdd());
        }
        [HttpPost("SellStock")]
        [Authorize]
        public async Task<IActionResult> SellStock([FromQuery] string portfolioName, [FromBody] string symbol)
        {
            {
                var user = await _userManager.FindByNameAsync(User.GetUsername());
                var userId = user?.Id;

                var portfolio = await _portfolioRepo.GetPortfolioWithStocks(userId, portfolioName);
                if (portfolio == null) return NotFound();

                var stock = portfolio.Stocks.FirstOrDefault(p => p.Symbol == symbol);

                if (stock != null)
                {
                    user.Balance += stock.RealTimePrice;
                    portfolio.Stocks.Remove(stock);
                }

                else return NotFound("Its stock non find");

                await _userManager.UpdateAsync(user);
                await _portfolioRepo.SaveAsync();

                return Ok(new
                {
                    message = "Stock sold successfully",
                    newBalance = user.Balance
                });
            }
        }

        [HttpGet("summary")]
        [Authorize]
        public async Task<IActionResult> GetPortfolioSummary()
        {
            var user = await _userManager.FindByNameAsync(User.GetUsername());
            var userId = user?.Id;

            var portfolios = await _portfolioRepo.GetUserPortfolios(userId);

            var summaries = portfolios.Select(p => new PortfolioSummaryDto
            {
                Id = p.Id,
                Name = p.Name,
                TotalPurchase = p.Stocks.Sum(s => s.PurchasePrice),
                TotalCurrent = p.Stocks.Sum(s => s.RealTimePrice)
            }).ToList();

            return Ok(summaries);
        }

        [HttpGet("{portfolioName}/details")]
        [Authorize]
        public async Task<IActionResult> GetPortfolioDetails(string portfolioName)
        {
            var userId = (await _userManager.FindByNameAsync(User.GetUsername()))?.Id;

            var portfolio = await _portfolioRepo.GetPortfolioWithStocks(userId, portfolioName);
            if (portfolio == null)
                return NotFound("Portfolio not found");

            var dto = portfolio.ToDetailDto();
            return Ok(dto);
        }

    }
}
