using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Interfaces;

namespace WebApplication1.BackgroundServices
{
    public class StockPriceUpdaterService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public StockPriceUpdaterService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await UpdatePrices();
                await Task.Delay(TimeSpan.FromMinutes(15), stoppingToken);
            }
        }

        private async Task UpdatePrices()
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDBContext>();
            var stockService = scope.ServiceProvider.GetRequiredService<IStockAPIService>();

            // Получаем уникальные символы
            var symbols = await context.Stocks
                .Select(s => s.Symbol)
                .Distinct()
                .ToListAsync();

            foreach (var symbol in symbols)
            {
                var stockData = await stockService.GetStockData(symbol);

                if (stockData == null)
                {
                    Console.WriteLine($"Failed to fetch {symbol}");
                    continue;
                }

                // Находим все акции с этим символом
                var stocksToUpdate = await context.Stocks
                    .Where(s => s.Symbol == symbol)
                    .ToListAsync();

                foreach (var stock in stocksToUpdate)
                {
                    stock.RealTimePrice = stockData.Value.realTimePrice;
                }

                Console.WriteLine($"Updated {symbol} to {stockData.Value.realTimePrice}");

                // Задержка, чтобы не превышать лимит запросов API
                await Task.Delay(12000);
            }

            await context.SaveChangesAsync();
        }
    }
}
