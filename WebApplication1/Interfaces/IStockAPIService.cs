namespace WebApplication1.Interfaces
{
    public interface IStockAPIService
    {
        public Task<(decimal purchasePrice, decimal realTimePrice)?> GetStockData(string symbol);
    }
}
