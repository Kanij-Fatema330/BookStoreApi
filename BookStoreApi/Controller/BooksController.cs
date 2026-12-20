using System.Security.Claims;
using BookStoreApi.BLL.DTO;
using BookStoreApi.BLL.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/books")]
[Authorize]
public class BooksController : ControllerBase
{
    private readonly IBookService _books;
    public BooksController(IBookService books) => _books = books;

    // Logged-in user er id JWT theke
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] string? title, [FromQuery] string? author,
        [FromQuery] Guid? categoryId, [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice,
        [FromQuery] bool? lowStock, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        return Ok(await _books.GetPage(title, author, categoryId, minPrice, maxPrice, lowStock, pageNumber, pageSize));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var book = await _books.GetById(id);
        return book == null ? NotFound() : Ok(book);
    }

    [HttpPost]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Create(CreatingBookDto dto)
    {
        return Ok(await _books.AddBook(dto, UserId));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Update(Guid id, UpdatingBookDto dto)
    {
        var book = await _books.UpdateBook(id, dto, UserId);
        return book == null ? NotFound() : Ok(book);
    }

    [HttpPut("{id}/price")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> UpdatePrice(Guid id, UpdatingPriceDto dto)
    {
        var book = await _books.UpdatePrice(id, dto.Price, UserId);
        return book == null ? NotFound() : Ok(book);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var message = await _books.Remove(id, UserId);
        return message == null ? NotFound() : Ok(new { message });
    }
}
