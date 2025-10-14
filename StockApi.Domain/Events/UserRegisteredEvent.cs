using MediatR;

namespace StockApi.Domain.Events
{
    public class UserRegisteredEvent : INotification
    {
        public int Id { get; }
        public string Email { get; }

        public UserRegisteredEvent(int userId, string email)
        {
            Id = userId;
            Email = email;
        }
    }
}