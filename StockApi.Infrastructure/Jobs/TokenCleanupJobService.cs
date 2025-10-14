using Microsoft.Extensions.Logging;
using StockApi.Domain.Interfaces;

namespace StockApi.Infrastructure.Jobs
{
    public class TokenCleanupJobService
    {
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly ILogger<TokenCleanupJobService> _logger;

        public TokenCleanupJobService(IRefreshTokenRepository refreshTokenRepository, ILogger<TokenCleanupJobService> logger)
        {
            _refreshTokenRepository = refreshTokenRepository;
            _logger = logger;
        }

        public async Task ExecuteAsync()
        {
            _logger.LogInformation("Starting cleanup of expired refresh tokens...");
            await _refreshTokenRepository.DeleteExpiredTokensAsync();
            _logger.LogInformation("Cleanup completed successfully!");
        }
    }
}