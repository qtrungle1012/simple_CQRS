using Moq;
using StockApi.Application.Common.Exceptions;
using StockApi.Application.Features.Auth.Commands.Login;
using StockApi.Application.Features.Auth.DTOs;
using StockApi.Application.Interfaces;
using StockApi.Application.Interfaces.Security;
using StockApi.Domain.Entities;
using StockApi.Domain.Interfaces;

namespace StockApi.UnitTests.Handlers.AuthTest
{
    public class LoginCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WithValidCredentials_ReturnsTokenResponse()
        {
            var userRepoMock = new Mock<IUserRepository>();
            var jwtServiceMock = new Mock<IJwtService>();
            var passwordHasherMock = new Mock<IPasswordHasher>();
            var refreshRepoMock = new Mock<IRefreshTokenRepository>();

            var user = new User { Id = 1, Username = "testuser", Password = "hashedPassword" };
            var tokenResponse = new TokenResponse { AccessToken = "access", RefreshToken = "refresh" };

            userRepoMock.Setup(r => r.GetByUsernameAsync("testuser"))
                        .ReturnsAsync(user);
            passwordHasherMock.Setup(p => p.VerifyPassword(user.Password, "password"))
                              .Returns(true);
            jwtServiceMock.Setup(j => j.GenerateToken(user))
                          .Returns(tokenResponse);

            var handler = new LoginCommandHandler(userRepoMock.Object,
                                                  jwtServiceMock.Object,
                                                  passwordHasherMock.Object,
                                                  refreshRepoMock.Object);

            var command = new LoginCommand { Username = "testuser", Password = "password" };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(tokenResponse, result);
            refreshRepoMock.Verify(r => r.RevokeAllUserTokensAsync(user.Id), Times.Once);
            refreshRepoMock.Verify(r => r.CreateRefreshToken(It.IsAny<Domain.Entities.RefreshToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_WithInvalidUsername_ThrowsApiException()
        {
            var userRepoMock = new Mock<IUserRepository>();
            var jwtServiceMock = new Mock<IJwtService>();
            var passwordHasherMock = new Mock<IPasswordHasher>();
            var refreshRepoMock = new Mock<IRefreshTokenRepository>();

            userRepoMock.Setup(r => r.GetByUsernameAsync("wronguser"))
                        .ReturnsAsync((User?)null);

            var handler = new LoginCommandHandler(userRepoMock.Object,
                                                  jwtServiceMock.Object,
                                                  passwordHasherMock.Object,
                                                  refreshRepoMock.Object);

            var command = new LoginCommand { Username = "wronguser", Password = "password" };

            await Assert.ThrowsAsync<ApiException>(() => handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_WithInvalidPassword_ThrowsApiException()
        {
  
            var userRepoMock = new Mock<IUserRepository>();
            var jwtServiceMock = new Mock<IJwtService>();
            var passwordHasherMock = new Mock<IPasswordHasher>();
            var refreshRepoMock = new Mock<IRefreshTokenRepository>();

            var user = new User { Id = 1, Username = "testuser", Password = "hashedPassword" };
            userRepoMock.Setup(r => r.GetByUsernameAsync("testuser"))
                        .ReturnsAsync(user);
            passwordHasherMock.Setup(p => p.VerifyPassword(user.Password, "wrongpassword"))
                              .Returns(false);

            var handler = new LoginCommandHandler(userRepoMock.Object,
                                                  jwtServiceMock.Object,
                                                  passwordHasherMock.Object,
                                                  refreshRepoMock.Object);

            var command = new LoginCommand { Username = "testuser", Password = "wrongpassword" };

            await Assert.ThrowsAsync<ApiException>(() => handler.Handle(command, CancellationToken.None));
        }
    }
}