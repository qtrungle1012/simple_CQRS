using MediatR;
using StockApi.Application.Features.Comments.DTOs;
using StockApi.Domain.Common;

namespace StockApi.Application.Features.Comments.Queries.GetCommentsPaged
{
    public class GetCommentsPagedQuery : IRequest<PageResponse<CommentDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int? StockId { get; set; }
        public int? UserId { get; set; }
        public string? Keyword { get; set; }
    }
}