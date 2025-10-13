using MediatR;
using StockApi.Application.Features.Stocks.DTOs;
using StockApi.Domain.Common;

namespace StockApi.Application.Features.Stocks.Queries.GetStocksPaged
{
    public class GetStocksPagedQuery : IRequest<PageResponse<StockDto>>
    {
         public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}