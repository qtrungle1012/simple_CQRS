using Moq;
using StockApi.Application.Features.Auth.Commands.Logout;
using StockApi.Domain.Entities;
using StockApi.Domain.Interfaces;

namespace StockApi.UnitTests.Handlers.Auth
{
    public class LogoutCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WithValidRefreshToken()
        {
            var refreshTokenRepositoryMock = new Mock<IRefreshTokenRepository>();
            var refreshToken = new RefreshToken
            {
                Token = "refreshtokentest",
            };
            refreshTokenRepositoryMock.Setup(r => r.GetByTokenAsync("refreshtokentest")).ReturnsAsync(refreshToken);
            refreshTokenRepositoryMock.Setup(r => r.InvalidateAsync(refreshToken)).Returns(Task.CompletedTask);

            var handler = new LogoutCommandHandler(refreshTokenRepositoryMock.Object);

            var command = new LogoutCommand { RefreshToken = "refreshtokentest" };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result); 
            refreshTokenRepositoryMock.Verify(r => r.GetByTokenAsync("refreshtokentest"), Times.Once);
            refreshTokenRepositoryMock.Verify(r => r.InvalidateAsync(refreshToken), Times.Once);
        }
    }
}