using System.Security.Claims;
using BookStoreApi.BLL.DTO;
using BookStoreApi.BLL.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/purchaseorders")]
[Authorize]
public class PurchaseOrdersController : ControllerBase
{
    private readonly IPurchaseOrderService _orders;
    public PurchaseOrdersController(IPurchaseOrderService orders) => _orders = orders;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Create(CreatingPurchaseOrderDto dto)
    {
        return Ok(await _orders.Create(dto, UserId));
    }

    [HttpGet]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> GetList([FromQuery] string? status, [FromQuery] Guid? supplierId,
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        return Ok(await _orders.GetPage(status, supplierId, pageNumber, pageSize));
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var order = await _orders.GetById(id);
        return order == null ? NotFound() : Ok(order);
    }

    [HttpPut("{id}/receive")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Receive(Guid id)
    {
        var order = await _orders.Receive(id, UserId);
        return order == null ? NotFound() : Ok(order);
    }

    [HttpPut("{id}/cancel")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var order = await _orders.Cancel(id, UserId);
        return order == null ? NotFound() : Ok(order);
    }
}
