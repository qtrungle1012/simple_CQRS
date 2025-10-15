using StockApi.Application;
using StockApi.Infrastructure;
using StockApi.WebApi.Configuration;
using StockApi.WebApi.Middleware;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Hangfire;
using StockApi.Infrastructure.Jobs;

var builder = WebApplication.CreateBuilder(args);

// 
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
{
    // tự động đăng ký các repo, service và hasher trong Infrastructure
    containerBuilder.RegisterAssemblyTypes(typeof(StockApi.Infrastructure.ConfigureServices).Assembly)
    .Where(t => t.Name.EndsWith("Repository") || t.Name.EndsWith("Service") || t.Name.EndsWith("Hasher"))
    .AsImplementedInterfaces()
    .InstancePerLifetimeScope();
});

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
// builder.Services.AddHostedService<TokenCleanupService>();

builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddHangfire(config =>
    config.UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHangfireServer();

builder.Services.AddApiVersioningConfiguration();

builder.Services.AddSwaggerDocumentation();

builder.Services.AddControllers();

var app = builder.Build();

app.UseHangfireDashboard("/hangfire");

// Đăng ký job dọn token hết hạn — dùng DI, KHÔNG dùng static
using (var scope = app.Services.CreateScope())
{
    var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
    recurringJobManager.AddOrUpdate<TokenCleanupJobService>(
        "cleanup-expired-tokens",
        job => job.ExecuteAsync(),
        Cron.Daily
    );
}

// using (var scope = app.Services.CreateScope())
// {
//     var services = scope.ServiceProvider;
//     var logger = services.GetRequiredService<ILogger<Program>>();

//     try
//     {
//         var context = services.GetRequiredService<ApplicationDbContext>();
//         // database và chạy migrations
//         context.Database.Migrate();
//     }
//     catch (Exception ex)
//     {
//         logger.LogError(ex, "An error occurred while migrating the database: {Message}", ex.Message);
//         throw; // stop app if migration fails
//     }
// }

// if (app.Environment.IsDevelopment())
// {
//     var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
//     app.UseSwaggerDocumentation(provider);
// }

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseGlobalExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Urls.Add("http://0.0.0.0:80");
app.Run();
public partial class Program { } 