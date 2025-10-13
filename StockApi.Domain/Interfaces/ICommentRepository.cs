using StockApi.Domain.Common;
using StockApi.Domain.Entities;


namespace StockApi.Domain.Interfaces
{
    public interface ICommentRepository : IGenericRepository<Comment>
    {
       Task<PageResponse<Comment>> GetPagedCommentsAsync(int pageNumber, int pageSize,
                                                            int? stockId = null,
                                                            int? userId = null,
                                                            string? keyword = null);
    }
}