using AutoMapper;
using MediatR;
using StockApi.Application.Features.Comments.DTOs;
using StockApi.Domain.Common;
using StockApi.Domain.Interfaces;

namespace StockApi.Application.Features.Comments.Queries.GetCommentsPaged
{
    public class GetCommentsPagedQueryHandler : IRequestHandler<GetCommentsPagedQuery, PageResponse<CommentDto>>
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IMapper _mapper;


        public GetCommentsPagedQueryHandler(ICommentRepository commentRepository,  IMapper mapper)
        {
            _commentRepository = commentRepository;
            _mapper = mapper;
        }
        public async Task<PageResponse<CommentDto>> Handle(GetCommentsPagedQuery request, CancellationToken cancellationToken)
        {
            var listComment = await _commentRepository.GetPagedCommentsAsync(request.PageNumber,
                                                                            request.PageSize,
                                                                            request.StockId,
                                                                            request.UserId,
                                                                            request.Keyword);
            var mappedItems = _mapper.Map<IEnumerable<CommentDto>>(listComment.Items);

            var res = new PageResponse<CommentDto>(
                mappedItems,
                listComment.TotalItems,
                listComment.PageNumber,
                listComment.PageSize
            );
            return res;
        }
    }
}