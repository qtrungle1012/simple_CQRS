using MediatR;
using StockApi.Application.Interfaces;
using StockApi.Domain.Events;

namespace StockApi.Application.EventHandlers
{
    public class UserRegisteredHandler : INotificationHandler<UserRegisteredEvent>
    {
        private readonly ISendLogService _sendLogService;

        public UserRegisteredHandler(ISendLogService sendLogService)
        {
            _sendLogService = sendLogService;
        }
        public async Task Handle(UserRegisteredEvent notification, CancellationToken cancellationToken)
        {
            var message = $"Send welcome log to user {notification.Email}";
            await _sendLogService.SendAsync(message);
        }
    }
}