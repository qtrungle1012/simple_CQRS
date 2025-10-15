using AutoMapper;
using Moq;
using StockApi.Application.Common.Mappings;
using StockApi.Application.Features.Comments.Commands.CreateComment;
using StockApi.Application.Features.Comments.Commands.DeleteComment;
using StockApi.Application.Features.Comments.Commands.UpdateComment;
using StockApi.Application.Features.Comments.DTOs;
using StockApi.Domain.Interfaces;

namespace StockApi.UnitTests.Handlers.CommentTest
{
    public class CommentCommandHandlerTests
    {
        private readonly Mock<ICommentRepository> _commentRepositoryMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly CreateCommentCommandHandler _handlerCreate;
        private readonly UpdateCommentCommandHandler _handlerUpdate;
        private readonly DeleteCommentCommandHandler _handlerDelete;


        public CommentCommandHandlerTests()
        {
            _commentRepositoryMock = new Mock<ICommentRepository>();
            _mapperMock = new Mock<IMapper>();
            _handlerCreate = new CreateCommentCommandHandler(_commentRepositoryMock.Object, _mapperMock.Object);
            _handlerUpdate = new UpdateCommentCommandHandler(_commentRepositoryMock.Object, _mapperMock.Object);
            _handlerDelete = new DeleteCommentCommandHandler(_commentRepositoryMock.Object);
        }

        [Fact]
        public async Task Test_HandlerCreateComment()
        {
            var requestComment = new CreateCommentCommand
            {
                UserId = 1,
                StockId = 2,
                Content = "Great stock!",
                Title = "Check comment test"
            };

            var commentEntity = new StockApi.Domain.Entities.Comment
            {
                Id = 10,
                Title = requestComment.Title,
                Content = requestComment.Content,
                UserId = requestComment.UserId,
                StockId = requestComment.StockId
            };
            var commentDto = new CommentDto
            {
                Id = 10,
                Title = requestComment.Title,
                Content = requestComment.Content
            };
            _commentRepositoryMock
                .Setup(r => r.CreateAsync(It.IsAny<StockApi.Domain.Entities.Comment>()))
                .ReturnsAsync(commentEntity);

            _mapperMock
                .Setup(m => m.Map<CommentDto>(commentEntity))
                .Returns(commentDto);

            // gọi handler với các mockdata
            var result = await _handlerCreate.Handle(requestComment, CancellationToken.None);

            // Assert
            _commentRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<StockApi.Domain.Entities.Comment>()), Times.Once);
            _mapperMock.Verify(m => m.Map<CommentDto>(commentEntity), Times.Once);

            Assert.NotNull(result);
            Assert.Equal(commentDto.Id, result.Id);
            Assert.Equal(commentDto.Title, result.Title);
            Assert.Equal(commentDto.Content, result.Content);
        }

        [Fact]
        public async Task Test_HandlerUpdateComment()
        {
            var oldComment = new StockApi.Domain.Entities.Comment { Id = 1, Title = "Old", Content = "Old Content" };
            _commentRepositoryMock.Setup(x => x.GetByIdAsync(oldComment.Id)).ReturnsAsync(oldComment);

            _mapperMock.Setup(m => m.Map<CommentDto>(It.IsAny<StockApi.Domain.Entities.Comment>()))
                .Returns((StockApi.Domain.Entities.Comment c) => new CommentDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Content = c.Content
                });

            var command = new UpdateCommentCommand
            {
                Id = 1,
                Title = "Updated Title",
                Content = "Updated Content"
            };
            // oldComment.MapFromUpdateCommand(command);

            // 
            var result = await _handlerUpdate.Handle(command, CancellationToken.None);

            _commentRepositoryMock.Verify(x => x.GetByIdAsync(command.Id), Times.Once);
            _commentRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<int>(), It.IsAny<StockApi.Domain.Entities.Comment>()), Times.Once);

            Assert.NotNull(result);
            Assert.Equal(command.Title, result.Title);
            Assert.Equal(command.Content, result.Content);
        }

        [Fact]
        public async Task Test_HandlerDeleteComment()
        {
             var oldComment = new StockApi.Domain.Entities.Comment { Id = 1, Title = "Old", Content = "Old Content delete" };
            _commentRepositoryMock.Setup(x => x.GetByIdAsync(oldComment.Id)).ReturnsAsync(oldComment);
            _commentRepositoryMock
                .Setup(x => x.DeleteAsync(oldComment.Id))
                .ReturnsAsync(1);
                
            var deleteCommentId = new DeleteCommentCommand
            {
                Id = 1
            };

            var result = await _handlerDelete.Handle(deleteCommentId, CancellationToken.None);
            _commentRepositoryMock.Verify(x => x.GetByIdAsync(oldComment.Id), Times.Once);
            _commentRepositoryMock.Verify(x => x.DeleteAsync(oldComment.Id), Times.Once);
            Assert.Equal(1, result);
        }
    }
}