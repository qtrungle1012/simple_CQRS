using MediatR;
using Microsoft.AspNetCore.Mvc;
using StockApi.Application.Common.Exceptions;
using StockApi.Application.Features.Comments.Commands.CreateComment;
using StockApi.Application.Features.Comments.Commands.DeleteComment;
using StockApi.Application.Features.Comments.Commands.UpdateComment;
using StockApi.Application.Features.Comments.DTOs;
using StockApi.Application.Features.Comments.Queries.GetComment;
using StockApi.Application.Features.Comments.Queries.GetCommentById;
using StockApi.Application.Features.Comments.Queries.GetCommentsPaged;
using StockApi.Domain.Common;
using StockApi.WebApi.Contracts.Common;

namespace StockApi.WebApi.Controllers.v1
{
    [Route("api/v{version:apiVersion}/commet")]
    [ApiController]
    [ApiVersion("1.0")]
    public class CommentController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CommentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var comments = await _mediator.Send(new GetCommentQuery());
            var response = new ApiResponse<List<CommentDto>>(ErrorCode.SUCCESS.Code, comments);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var comment = await _mediator.Send(new GetCommentByIdQuery() { Id = id });
            var response = new ApiResponse<CommentDto>(ErrorCode.SUCCESS.Code, comment);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCommentCommand createCommentCommand)
        {
           
            var createdComment = await _mediator.Send(createCommentCommand);
            var res = new ApiResponse<CommentDto>(ErrorCode.SUCCESS.Code, createdComment);
            return Ok(res);
           
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCommentCommand updateCommentCommand)
        {
          
            var update = await _mediator.Send(updateCommentCommand);
            var res = new ApiResponse<CommentDto>(ErrorCode.SUCCESS.Code, update);
            return Ok(res);
            
           
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteCommentCommand() { Id = id });
            var response = new ApiResponse<int>(ErrorCode.SUCCESS.Code, result);
            return Ok(response);
        }
        
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] GetCommentsPagedQuery getCommentsPagedQuery)
        {
            var result = await _mediator.Send(new GetCommentsPagedQuery() {
                PageNumber = getCommentsPagedQuery.PageNumber,
                PageSize = getCommentsPagedQuery.PageSize,
                StockId = getCommentsPagedQuery.StockId,
                UserId = getCommentsPagedQuery.UserId,
                Keyword = getCommentsPagedQuery.Keyword
            });
            var response = new ApiResponse<PageResponse<CommentDto>>(ErrorCode.SUCCESS.Code, result);
            return Ok(response);

        }

    }
}