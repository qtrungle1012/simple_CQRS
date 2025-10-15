using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockApi.Infrastructure.Data;

namespace StockApi.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class HealthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<HealthController> _logger;

    public HealthController(
        ApplicationDbContext context,
        ILogger<HealthController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "Healthy",
            timestamp = DateTime.UtcNow,
            service = "Stock API",
            version = "1.0.0"
        });
    }

    [HttpGet("detailed")]
    public async Task<IActionResult> GetDetailed()
    {
        var health = new Dictionary<string, object>
        {
            { "status", "Healthy" },
            { "timestamp", DateTime.UtcNow },
            { "service", "Stock API" },
            { "version", "1.0.0" }
        };

        try
        {
            // Check database connectivity
            await _context.Database.CanConnectAsync();
            health["database"] = "Connected";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database health check failed");
            health["database"] = "Disconnected";
            health["status"] = "Unhealthy";
            return StatusCode(503, health);
        }

        return Ok(health);
    }
}