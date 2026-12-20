using System.Security.Claims;
using BookStoreApi.BLL.DTO;
using BookStoreApi.BLL.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Manager,Admin")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reports;
    public ReportsController(IReportService reports) => _reports = reports;

    [HttpGet("sales")]
    public async Task<IActionResult> Sales([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        return Ok(await _reports.GetSalesReport(from, to));
    }

    [HttpGet("top-books")]
    public async Task<IActionResult> TopBooks([FromQuery] int take = 10)
    {
        return Ok(await _reports.GetTopBooks(take));
    }
}
