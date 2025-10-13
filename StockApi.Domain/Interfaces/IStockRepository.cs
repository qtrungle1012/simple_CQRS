using StockApi.Domain.Common;
using StockApi.Domain.Entities;

namespace StockApi.Domain.Interfaces
{
    public interface IStockRepository : IGenericRepository<Stock>
    {
        Task<PageResponse<Stock>> GetPagedStocksAsync(int pageNumber, int pageSize);
    }
}