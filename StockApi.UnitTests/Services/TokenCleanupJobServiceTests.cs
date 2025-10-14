
using Microsoft.Extensions.Logging;
using Moq;
using StockApi.Domain.Interfaces;
using StockApi.Infrastructure.Jobs;

namespace StockApi.UnitTests.Services
{
    public class TokenCleanupJobServiceTests
    {
        [Fact]
        public async Task ExecuteAsync_CallsDeleteExpiredTokensOnce()
        {
            var repoMock = new Mock<IRefreshTokenRepository>();
            repoMock.Setup(r => r.DeleteExpiredTokensAsync()).Returns(Task.CompletedTask);

            var loggerMock = new Mock<ILogger<TokenCleanupJobService>>();

            var service = new TokenCleanupJobService(repoMock.Object, loggerMock.Object);

            await service.ExecuteAsync();

            repoMock.Verify(r => r.DeleteExpiredTokensAsync(), Times.Once);
        }
    }
}