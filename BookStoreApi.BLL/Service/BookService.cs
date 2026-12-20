using AutoMapper;
using BookStoreApi.BLL.DTO;
using BookStoreApi.DAL.Model;
using BookStoreApi.DAL.Repository;

namespace BookStoreApi.BLL.Service;

public interface IBookService
{
    Task<PagedResult<ReturningBookDto>> GetPage(string? title, string? author, Guid? catagoryId,
        decimal? minPrice, decimal? maxPrice, bool? lowStock, int pageNumber, int pageSize);
    Task<ReturningBookDto?> GetById(Guid id);
    Task<ReturningBookDto> AddBook(CreatingBookDto dto, Guid managerId);
    Task<ReturningBookDto?> UpdateBook(Guid id, UpdatingBookDto dto, Guid managerId);
    Task<ReturningBookDto?> UpdatePrice(Guid id, decimal price, Guid managerId);
    Task<string?> Remove(Guid id, Guid managerId); // null = book pawa jayni, noile message
}

public class BookService : IBookService
{
    private readonly IBookRepository _books;
    private readonly IMapper _mapper;
    private readonly IAuditService _audit;

    public BookService(IBookRepository books, IMapper mapper, IAuditService audit)
    {
        _books = books;
        _mapper = mapper;
        _audit = audit;
    }

    public async Task<PagedResult<ReturningBookDto>> GetPage(string? title, string? author, Guid? catagoryId,
        decimal? minPrice, decimal? maxPrice, bool? lowStock, int pageNumber, int pageSize)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var (items, total) = await _books.GetPage(title, author, catagoryId, minPrice, maxPrice, lowStock, pageNumber, pageSize);
        return new PagedResult<ReturningBookDto>
        {
            Items = _mapper.Map<List<ReturningBookDto>>(items),
            TotalCount = total, PageNumber = pageNumber, PageSize = pageSize
        };
    }

    public async Task<ReturningBookDto?> GetById(Guid id)
    {
        var book = await _books.GetById(id);
        return book == null ? null : _mapper.Map<ReturningBookDto>(book);
    }

    public async Task<ReturningBookDto> AddBook(CreatingBookDto dto, Guid managerId)
    {
        if (dto.Price <= 0) throw new BusinessException("Price must be greater than 0.");
        if (!await _books.CatagoryExists(dto.CatagoryId)) throw new BusinessException("Catagory not found.");
        if (await _books.GetByIsbn(dto.ISBN) != null) throw new BusinessException("A book with this ISBN already exists.");

        var book = _mapper.Map<Book>(dto);
        await _books.AddBook(book);

        await _audit.Log(managerId, "Create", "Book", book.BookId.ToString());
        return _mapper.Map<ReturningBookDto>(book);
    }

    public async Task<ReturningBookDto?> UpdateBook(Guid id, UpdatingBookDto dto, Guid managerId)
    {
        var book = await _books.GetById(id);
        if (book == null) return null;

        if (dto.Price <= 0) throw new BusinessException("Price must be greater than 0.");
        if (!await _books.CatagoryExists(dto.CatagoryId)) throw new BusinessException("Catagory not found.");
        var sameIsbn = await _books.GetByIsbn(dto.ISBN);
        if (sameIsbn != null && sameIsbn.BookId != id) throw new BusinessException("A book with this ISBN already exists.");

        _mapper.Map(dto, book); // stock DTO-te nai, tai stock change hobe na
        await _books.UpdateBook(book);

        await _audit.Log(managerId, "Update", "Book", id.ToString());
        return _mapper.Map<ReturningBookDto>(book);
    }

    public async Task<ReturningBookDto?> UpdatePrice(Guid id, decimal price, Guid managerId)
    {
        if (price <= 0) throw new BusinessException("Price must be greater than 0.");
        var book = await _books.GetById(id);
        if (book == null) return null;

        book.Price = price;
        await _books.UpdateBook(book);

        await _audit.Log(managerId, "PriceChange", "Book", id.ToString());
        return _mapper.Map<ReturningBookDto>(book);
    }

    public async Task<string?> Remove(Guid id, Guid managerId)
    {
        var book = await _books.GetById(id);
        if (book == null) return null;

        // Order ba sale-e thakle delete na, deactivate
        if (await _books.IsInAnyOrderOrSale(id))
        {
            book.IsActive = false;
            await _books.UpdateBook(book);
            await _audit.Log(managerId, "Deactivate", "Book", id.ToString());
            return "Book is used in orders or sales, so it was deactivated instead of deleted.";
        }

        await _books.Remove(book);
        await _audit.Log(managerId, "Delete", "Book", id.ToString());
        return "Book deleted.";
    }
}
