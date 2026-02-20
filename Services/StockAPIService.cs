using Newtonsoft.Json.Linq;
using System.Globalization;
using WebApplication1.Interfaces;

namespace WebApplication1.Services
{
    public class StockAPIService : IStockAPIService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public StockAPIService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<(decimal purchasePrice, decimal realTimePrice)?> GetStockData(string symbol)
        {
            var apiKey = "d6a7nepr01qqjvbpdrn0d6a7nepr01qqjvbpdrng"; 
            var url = $"https://finnhub.io/api/v1/quote?symbol={symbol}&token={apiKey}";

            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return null;

            var jsonString = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(jsonString);

            if (json["c"].ToString() == "0")
                return null;

            decimal realTimePrice = json["c"].Value<decimal>();

            return (realTimePrice, realTimePrice);
        }
    }
}
