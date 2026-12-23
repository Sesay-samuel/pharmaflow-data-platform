using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace PharmaFlow.Api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    private readonly NpgsqlDataSource _dataSource;
    private readonly ILogger<HealthController> _logger;

    public HealthController(
        NpgsqlDataSource dataSource,
        ILogger<HealthController> logger)
    {
        _dataSource = dataSource;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetHealth(
        CancellationToken cancellationToken)
    {
        try
        {
            await using var connection =
                await _dataSource.OpenConnectionAsync(
                    cancellationToken);

            await using var command =
                new NpgsqlCommand("SELECT 1", connection);

            await command.ExecuteScalarAsync(cancellationToken);

            return Ok(new
            {
                service = "PharmaFlow API",
                status = "Healthy",
                database = "Connected",
                timestamp = DateTime.UtcNow
            });
        }
        catch (NpgsqlException ex)
        {
            _logger.LogError(ex, "Database connection failed.");

            return StatusCode(503, new
            {
                service = "PharmaFlow API",
                status = "Unhealthy",
                database = "Disconnected"
            });
        }
    }
}