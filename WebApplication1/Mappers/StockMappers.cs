using WebApplication1.Dtos.Stock;
using WebApplication1.Models;

namespace WebApplication1.Mappers
{
    public static class StockMappers
    {
        public static StockDto ToStockDto(this Stock stockmodel)
        {
            return new StockDto
            {
                Id = stockmodel.Id,
                Symbol = stockmodel.Symbol,
                PurchasePrice = stockmodel.PurchasePrice,
                RealTimePrice = stockmodel.RealTimePrice,
                Comments = stockmodel.Comments.Select(c => c.ToCommentDto()).ToList()

            };
        }
        public static Stock ToStockFromCreateDTO(this CreateStockRequestDto stockDto)
        {
            return new Stock
            {
                Symbol = stockDto.Symbol,
                PurchasePrice = stockDto.PurchasePrice,
                RealTimePrice = stockDto.RealTimePrice,
            };

        }
    }
}
