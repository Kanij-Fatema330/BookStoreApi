using System.Security.Claims;
using BookStoreApi.BLL.DTO;
using BookStoreApi.BLL.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/customers")]
[Authorize]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customers;
    public CustomersController(ICustomerService customers) => _customers = customers;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    [Authorize(Roles = "SalesExecutive,Manager,Admin")]
    public async Task<IActionResult> GetList([FromQuery] string? search, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        return Ok(await _customers.GetPage(search, pageNumber, pageSize));
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "SalesExecutive,Manager,Admin")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var customer = await _customers.GetById(id);
        return customer == null ? NotFound() : Ok(customer);
    }

    [HttpPost]
    [Authorize(Roles = "SalesExecutive")]
    public async Task<IActionResult> Create(CreatingCustomerDto dto)
    {
        return Ok(await _customers.Create(dto, UserId));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "SalesExecutive")]
    public async Task<IActionResult> Update(Guid id, UpdatingCustomerDto dto)
    {
        var customer = await _customers.Update(id, dto, UserId);
        return customer == null ? NotFound() : Ok(customer);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "SalesExecutive,Manager")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _customers.Remove(id, UserId);
        return deleted ? Ok(new { message = "Customer deleted." }) : NotFound();
    }
}
