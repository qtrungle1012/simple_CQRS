
namespace StockApi.Application.Interfaces
{
    public interface ISendLogService
    {
         Task SendAsync(string message);
    }
}