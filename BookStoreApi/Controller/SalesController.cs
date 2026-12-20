using System.Security.Claims;
using BookStoreApi.BLL.DTO;
using BookStoreApi.BLL.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/sales")]
[Authorize]
public class SalesController : ControllerBase
{
    private readonly ISaleService _sales;
    public SalesController(ISaleService sales) => _sales = sales;

    // SoldByUserId request body theke na, JWT theke
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool SeesAll => User.IsInRole("Manager") || User.IsInRole("Admin");

    [HttpPost]
    [Authorize(Roles = "SalesExecutive")]
    public async Task<IActionResult> Create(CreatingSaleDto dto)
    {
        return Ok(await _sales.Create(dto, UserId));
    }

    [HttpGet]
    [Authorize(Roles = "SalesExecutive,Manager,Admin")]
    public async Task<IActionResult> GetList([FromQuery] DateTime? from, [FromQuery] DateTime? to,
        [FromQuery] Guid? customerId, [FromQuery] string? status,
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        return Ok(await _sales.GetPage(UserId, SeesAll, from, to, customerId, status, pageNumber, pageSize));
    }

    [HttpGet("my-summary")]
    [Authorize(Roles = "SalesExecutive")]
    public async Task<IActionResult> MySummary()
    {
        return Ok(await _sales.GetMySummary(UserId));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "SalesExecutive,Manager,Admin")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var sale = await _sales.GetById(id, UserId, SeesAll);
        return sale == null ? NotFound() : Ok(sale);
    }

    [HttpPut("{id:guid}/cancel")]
    [Authorize(Roles = "SalesExecutive")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var sale = await _sales.Cancel(id, UserId);
        return sale == null ? NotFound() : Ok(sale);
    }
}
