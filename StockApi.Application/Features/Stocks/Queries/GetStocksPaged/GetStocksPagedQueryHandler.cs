using AutoMapper;
using MediatR;
using StockApi.Application.Features.Stocks.DTOs;
using StockApi.Domain.Common;
using StockApi.Domain.Interfaces;

namespace StockApi.Application.Features.Stocks.Queries.GetStocksPaged
{
    public class GetStocksPagedQueryHandler : IRequestHandler<GetStocksPagedQuery, PageResponse<StockDto>>
    {
        private readonly IStockRepository _stockRepository;
        private readonly IMapper _mapper;


        public GetStocksPagedQueryHandler(IStockRepository stockRepository,  IMapper mapper)
        {
            _stockRepository = stockRepository;
            _mapper = mapper;
        }

        public async Task<PageResponse<StockDto>> Handle(GetStocksPagedQuery request, CancellationToken cancellationToken)
        {
            var listStock = await _stockRepository.GetPagedStocksAsync(request.PageNumber, request.PageSize);
            var mappedItems = _mapper.Map<IEnumerable<StockDto>>(listStock.Items);

            var res = new PageResponse<StockDto>(
                mappedItems,
                listStock.TotalItems,
                listStock.PageNumber,
                listStock.PageSize
            );
            return res;
        }
    }
}