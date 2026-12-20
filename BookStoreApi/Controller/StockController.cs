using System.Security.Claims;
using BookStoreApi.BLL.DTO;
using BookStoreApi.BLL.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/stock")]
[Authorize(Roles = "Manager,Admin")]
public class StockController : ControllerBase
{
    private readonly IStockService _stock;
    public StockController(IStockService stock) => _stock = stock;

    [HttpGet("low-stock")]
    public async Task<IActionResult> LowStock()
    {
        return Ok(await _stock.GetLowStock());
    }

    [HttpGet("book/{bookId}/movements")]
    public async Task<IActionResult> Movements(Guid bookId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _stock.GetMovements(bookId, pageNumber, pageSize);
        return result == null ? NotFound() : Ok(result);
    }
}
