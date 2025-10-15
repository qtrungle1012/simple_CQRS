using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;

namespace StockApi.IntegrationTests
{
    public class CustomWebApplicationFactory<TStartup> : WebApplicationFactory<TStartup> where TStartup : class
    {
        protected override IHost CreateHost(IHostBuilder builder)
        {
         
            var projectDir = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "../../../..", "StockApi.WebApi"));
            builder.UseContentRoot(projectDir);

            return base.CreateHost(builder);
        }
    }
}