using StockApi.Application.Interfaces;

namespace StockApi.Infrastructure.Service
{
    public class SendLogService : ISendLogService
    {
        public Task SendAsync(string message)
        {
            // demo gui mail in ra console
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==============================================");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[MAIL LOG] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}]");
            
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"→ {message}");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==============================================\n");
            
            Console.ResetColor();

            return Task.CompletedTask;
        }
    }
}