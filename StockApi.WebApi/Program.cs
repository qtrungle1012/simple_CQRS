using StockApi.Application;
using StockApi.Infrastructure;
using StockApi.Infrastructure.Service;
using StockApi.WebApi.Configuration;
using StockApi.WebApi.Middleware;
using Microsoft.AspNetCore.Mvc.ApiExplorer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddHostedService<TokenCleanupService>();

builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddApiVersioningConfiguration();

builder.Services.AddSwaggerDocumentation();

builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
    app.UseSwaggerDocumentation(provider);
}

app.UseHttpsRedirection();
app.UseGlobalExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();