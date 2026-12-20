using BookStoreApi.DAL.EF;
using BookStoreApi.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.DAL.Repository;

public interface IStockMovementRepository
{
    Task<StockMovement> AddMovement(StockMovement movement);
    Task<(List<StockMovement> items, int total)> GetByBook(Guid bookId, int pageNumber, int pageSize);
}

public class StockMovementRepository : IStockMovementRepository
{
    private readonly AppDbContext _db;
    public StockMovementRepository(AppDbContext db) => _db = db;

    public async Task<StockMovement> AddMovement(StockMovement movement)
    {
        _db.StockMovements.Add(movement);
        await _db.SaveChangesAsync();
        return movement;
    }

    public async Task<(List<StockMovement> items, int total)> GetByBook(Guid bookId, int pageNumber, int pageSize)
    {
        var q = _db.StockMovements.AsNoTracking().Where(m => m.BookId == bookId);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(m => m.Date)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }
}
