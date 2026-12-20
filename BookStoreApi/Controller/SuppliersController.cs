using System.Security.Claims;
using BookStoreApi.BLL.DTO;
using BookStoreApi.BLL.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/suppliers")]
[Authorize]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _suppliers;
    public SuppliersController(ISupplierService suppliers) => _suppliers = suppliers;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> GetList([FromQuery] string? name, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        return Ok(await _suppliers.GetPage(name, pageNumber, pageSize));
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var supplier = await _suppliers.GetById(id);
        return supplier == null ? NotFound() : Ok(supplier);
    }

    [HttpPost]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Create(CreatingSupplierDto dto)
    {
        return Ok(await _suppliers.Create(dto, UserId));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Update(Guid id, UpdatingSupplierDto dto)
    {
        var supplier = await _suppliers.Update(id, dto, UserId);
        return supplier == null ? NotFound() : Ok(supplier);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _suppliers.Remove(id, UserId);
        return deleted ? Ok(new { message = "Supplier deleted." }) : NotFound();
    }
}
