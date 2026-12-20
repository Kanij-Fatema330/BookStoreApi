using BookStoreApi.DAL.EF;
using BookStoreApi.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.DAL.Repository;

public interface IBookRepository
{
    Task<Book> AddBook(Book book);
    Task<Book> UpdateBook(Book book);
    Task<bool> Remove(Book book);
    Task<Book?> GetById(Guid id);
    Task<Book?> GetByIsbn(string isbn);
    Task<(List<Book> items, int total)> GetPage(string? title, string? author, Guid? catagoryId,
        decimal? minPrice, decimal? maxPrice, bool? lowStock, int pageNumber, int pageSize);
    Task<List<Book>> GetLowStock();
    Task<bool> IsInAnyOrderOrSale(Guid bookId);
    Task<bool> CatagoryExists(Guid catagoryId);
}

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _db;
    public BookRepository(AppDbContext db) => _db = db;

    public async Task<Book> AddBook(Book book)
    {
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        await LoadCatagory(book);
        return book;
    }

    public async Task<Book> UpdateBook(Book book)
    {
        _db.Books.Update(book);
        await _db.SaveChangesAsync();
        await LoadCatagory(book);
        return book;
    }

    public async Task<bool> Remove(Book book)
    {
        _db.Books.Remove(book);
        return await _db.SaveChangesAsync() > 0;
    }

    public Task<Book?> GetById(Guid id) =>
        _db.Books.Include(b => b.Catagory).FirstOrDefaultAsync(b => b.BookId == id);

    public Task<Book?> GetByIsbn(string isbn) =>
        _db.Books.FirstOrDefaultAsync(b => b.ISBN == isbn);

    public async Task<(List<Book> items, int total)> GetPage(string? title, string? author, Guid? catagoryId,
        decimal? minPrice, decimal? maxPrice, bool? lowStock, int pageNumber, int pageSize)
    {
        var q = _db.Books.AsNoTracking().Include(b => b.Catagory).AsQueryable();

        if (!string.IsNullOrWhiteSpace(title)) q = q.Where(b => b.Title.Contains(title));
        if (!string.IsNullOrWhiteSpace(author)) q = q.Where(b => b.Author.Contains(author));
        if (catagoryId.HasValue) q = q.Where(b => b.CatagoryId == catagoryId.Value);
        if (minPrice.HasValue) q = q.Where(b => b.Price >= minPrice.Value);
        if (maxPrice.HasValue) q = q.Where(b => b.Price <= maxPrice.Value);
        if (lowStock == true) q = q.Where(b => b.StockQuantity <= b.ReorderLevel);

        var total = await q.CountAsync();
        var items = await q.OrderBy(b => b.Title)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }

    public Task<List<Book>> GetLowStock() =>
        _db.Books.AsNoTracking().Include(b => b.Catagory)
            .Where(b => b.StockQuantity <= b.ReorderLevel)
            .OrderBy(b => b.StockQuantity).ToListAsync();

    public async Task<bool> IsInAnyOrderOrSale(Guid bookId) =>
        await _db.PurchaseOrderItems.AnyAsync(i => i.BookId == bookId) ||
        await _db.SaleItems.AnyAsync(i => i.BookId == bookId);

    public Task<bool> CatagoryExists(Guid catagoryId) =>
        _db.Set<Catagory>().AnyAsync(c => c.CatagoryId == catagoryId);

    private async Task LoadCatagory(Book book)
    {
        var reference = _db.Entry(book).Reference(b => b.Catagory);
        if (!reference.IsLoaded) await reference.LoadAsync();
    }
}
