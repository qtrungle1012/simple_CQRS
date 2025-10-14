using MediatR;
using Microsoft.AspNetCore.Mvc;
using StockApi.Application.Common.Exceptions;
using StockApi.Application.Features.Stocks.Commands.CreateStock;
using StockApi.Application.Features.Stocks.Commands.DeleteStock;
using StockApi.Application.Features.Stocks.Commands.UpdateStock;
using StockApi.Application.Features.Stocks.DTOs;
using StockApi.Application.Features.Stocks.Queries.GetStockById;
using StockApi.Application.Features.Stocks.Queries.GetStocks;
using StockApi.Application.Features.Stocks.Queries.GetStocksPaged;
using StockApi.Domain.Common;
using StockApi.WebApi.Contracts.Common;

namespace StockApi.WebApi.Controllers.v1
{
    [Route("api/v{version:apiVersion}/stock")]
    [ApiController]
    [ApiVersion("1.0")]
    public class StockController : ControllerBase
    {
        private readonly IMediator _mediator;
        public StockController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var stocks = await _mediator.Send(new GetStockQuery());
            var response = new ApiResponse<List<StockDto>>(ErrorCode.SUCCESS.Code, stocks);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var stock = await _mediator.Send(new GetStockByIdQuery() { Id = id });
            var response = new ApiResponse<StockDto>(ErrorCode.SUCCESS.Code, stock);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteStockCommand() { Id = id });
            var response = new ApiResponse<int>(ErrorCode.SUCCESS.Code, result);
            return Ok(response);
        }

       [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateStockCommand createStockCommand)
        {
          
            var createdStock = await _mediator.Send(createStockCommand);
            var res = new ApiResponse<StockDto>(ErrorCode.SUCCESS.Code, createdStock);
            return Ok(res);
           
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateStockCommand updateStockCommand)
        {
            if (id != updateStockCommand.Id)
            {
                updateStockCommand.Id = id;
            }
            var update = await _mediator.Send(updateStockCommand);
            var res = new ApiResponse<StockDto>(ErrorCode.SUCCESS.Code, update);
            return Ok(res);
        }
        
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] GetStocksPagedQuery getStocksPagedQuery)
        {
            var result = await _mediator.Send(new GetStocksPagedQuery() {PageNumber= getStocksPagedQuery.PageNumber, PageSize = getStocksPagedQuery.PageSize});
            var response = new ApiResponse<PageResponse<StockDto>>(ErrorCode.SUCCESS.Code, result);
            return Ok(response);

        }
    }
}