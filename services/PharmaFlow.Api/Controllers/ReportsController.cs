using Microsoft.AspNetCore.Mvc;
using PharmaFlow.Api.Models;
using PharmaFlow.Api.Services;

namespace PharmaFlow.Api.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly ReportsService _reportsService;

    public ReportsController(ReportsService reportsService)
    {
        _reportsService = reportsService;
    }

    [HttpGet("branches")]
    public async Task<ActionResult<List<BranchRevenue>>> GetBranchRevenue(
        CancellationToken cancellationToken)
    {
        var results = await _reportsService
            .GetBranchRevenueAsync(cancellationToken);

        return Ok(results);
    }

    [HttpGet("medicines")]
    public async Task<ActionResult<List<MedicineRevenue>>> GetMedicineRevenue(
        CancellationToken cancellationToken)
    {
        var results = await _reportsService
            .GetMedicineRevenueAsync(cancellationToken);

        return Ok(results);
    }

    [HttpGet("suppliers")]
    public async Task<ActionResult<List<SupplierSpending>>> GetSupplierSpending(
        CancellationToken cancellationToken)
    {
        var results = await _reportsService
            .GetSupplierSpendingAsync(cancellationToken);

        return Ok(results);
    }
}