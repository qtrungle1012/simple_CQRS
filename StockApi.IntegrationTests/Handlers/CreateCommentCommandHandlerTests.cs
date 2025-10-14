using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StockApi.Application.Features.Comments.Commands.CreateComment;
using StockApi.Application.Features.Comments.DTOs;
using StockApi.Infrastructure.Data;
using StockApi.Infrastructure.Repository;

namespace StockApi.IntegrationTests.Handlers
{
    public class CreateCommentCommandHandlerTests
    {
        private readonly IMapper _mapper;

        public CreateCommentCommandHandlerTests()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddMaps(typeof(CreateCommentCommandHandler).Assembly);
            });
            _mapper = config.CreateMapper();
        }

        [Fact]
        public async Task Handle_ShouldCreateComment()
        {
            // ta InMemory DB
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                            .UseInMemoryDatabase(databaseName: "TestDb_CreateComment")
                            .Options;

            await using var context = new ApplicationDbContext(options);

            var commentRepo = new CommentRepository(context);

            var handler = new CreateCommentCommandHandler(commentRepo, _mapper);

            var command = new CreateCommentCommand
            {
                Content = "This is an integration test comment",
                UserId = 1,
                StockId = 1
            };

            CommentDto result = await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(command.Content, result.Content);

            var commentInDb = await context.Comments.FirstOrDefaultAsync(c => c.Id == result.Id);
            Assert.NotNull(commentInDb);
            Assert.Equal(command.Content, commentInDb.Content);
            Assert.Equal(command.UserId, commentInDb.UserId);
            Assert.Equal(command.StockId, commentInDb.StockId);
        }
    }
}