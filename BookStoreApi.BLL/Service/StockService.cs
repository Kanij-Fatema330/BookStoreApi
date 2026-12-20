using AutoMapper;
using BookStoreApi.BLL.DTO;
using BookStoreApi.DAL.Model;
using BookStoreApi.DAL.Repository;

namespace BookStoreApi.BLL.Service;

public interface IStockService
{
    // Sales person eta call korbe
    Task<bool> DecreaseStock(Guid bookId, int quantity, Guid referenceId);
    // movementType: "PurchaseIn" (order receive) ba "Return" (sale cancel, default)
    Task<bool> IncreaseStock(Guid bookId, int quantity, Guid referenceId, string movementType = "Return");
    Task<List<ReturningBookDto>> GetLowStock();
    Task<PagedResult<ReturningStockMovementDto>?> GetMovements(Guid bookId, int pageNumber, int pageSize);
}

public class StockService : IStockService
{
    private readonly IBookRepository _books;
    private readonly IStockMovementRepository _movements;
    private readonly IMapper _mapper;

    public StockService(IBookRepository books, IStockMovementRepository movements, IMapper mapper)
    {
        _books = books;
        _movements = movements;
        _mapper = mapper;
    }

    // Transaction ekhane nai. Je service eta call kore (receive / sale) shei transaction khole.
    public async Task<bool> DecreaseStock(Guid bookId, int quantity, Guid referenceId)
    {
        var book = await _books.GetById(bookId);
        if (book == null || quantity <= 0 || book.StockQuantity < quantity) return false;

        book.StockQuantity -= quantity;
        await _books.UpdateBook(book);
        await _movements.AddMovement(new StockMovement
        {
            BookId = bookId, Type = "SaleOut", Quantity = quantity,
            Date = DateTime.UtcNow, ReferenceId = referenceId
        });
        return true;
    }

    public async Task<bool> IncreaseStock(Guid bookId, int quantity, Guid referenceId, string movementType = "Return")
    {
        var book = await _books.GetById(bookId);
        if (book == null || quantity <= 0) return false;

        book.StockQuantity += quantity;
        await _books.UpdateBook(book);
        await _movements.AddMovement(new StockMovement
        {
            BookId = bookId, Type = movementType, Quantity = quantity,
            Date = DateTime.UtcNow, ReferenceId = referenceId
        });
        return true;
    }

    public async Task<List<ReturningBookDto>> GetLowStock()
    {
        var books = await _books.GetLowStock();
        return _mapper.Map<List<ReturningBookDto>>(books);
    }

    public async Task<PagedResult<ReturningStockMovementDto>?> GetMovements(Guid bookId, int pageNumber, int pageSize)
    {
        if (await _books.GetById(bookId) == null) return null;
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var (items, total) = await _movements.GetByBook(bookId, pageNumber, pageSize);
        return new PagedResult<ReturningStockMovementDto>
        {
            Items = _mapper.Map<List<ReturningStockMovementDto>>(items),
            TotalCount = total, PageNumber = pageNumber, PageSize = pageSize
        };
    }
}
