using BookStoreApi.DAL.EF;
using BookStoreApi.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.DAL.Repository;

public record TopBookRow(Guid BookId, string Title, int QuantitySold, decimal Revenue);

public interface ISaleRepository
{
    Task<Sale> AddSale(Sale sale);
    Task<Sale> UpdateSale(Sale sale);
    Task<Sale?> GetById(Guid id, bool withItems);
    Task<(List<Sale> items, int total)> GetPage(Guid? soldByUserId, DateTime? from, DateTime? toExclusive,
        Guid? customerId, string? status, int pageNumber, int pageSize);
    Task<(int count, decimal revenue)> GetUserSummary(Guid userId);
    Task<(int count, decimal discount, decimal revenue)> GetTotals(DateTime from, DateTime toExclusive);
    Task<List<TopBookRow>> GetTopBooks(int take);
}

public class SaleRepository : ISaleRepository
{
    private readonly AppDbContext _db;
    public SaleRepository(AppDbContext db) => _db = db;

    public async Task<Sale> AddSale(Sale sale)
    {
        _db.Sales.Add(sale);
        await _db.SaveChangesAsync();
        return sale;
    }

    public async Task<Sale> UpdateSale(Sale sale)
    {
        _db.Sales.Update(sale);
        await _db.SaveChangesAsync();
        return sale;
    }

    public Task<Sale?> GetById(Guid id, bool withItems)
    {
        var q = _db.Sales.Include(s => s.Customer).AsQueryable();
        if (withItems) q = q.Include(s => s.Items).ThenInclude(i => i.Book);
        return q.FirstOrDefaultAsync(s => s.SaleId == id);
    }

    public async Task<(List<Sale> items, int total)> GetPage(Guid? soldByUserId, DateTime? from, DateTime? toExclusive,
        Guid? customerId, string? status, int pageNumber, int pageSize)
    {
        var q = _db.Sales.AsNoTracking()
            .Include(s => s.Customer)
            .Include(s => s.Items).ThenInclude(i => i.Book)
            .AsQueryable();

        if (soldByUserId.HasValue) q = q.Where(s => s.SoldByUserId == soldByUserId.Value);
        if (from.HasValue) q = q.Where(s => s.SaleDate >= from.Value);
        if (toExclusive.HasValue) q = q.Where(s => s.SaleDate < toExclusive.Value);
        if (customerId.HasValue) q = q.Where(s => s.CustomerId == customerId.Value);
        if (!string.IsNullOrWhiteSpace(status)) q = q.Where(s => s.Status == status);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(s => s.SaleDate)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }

    public async Task<(int count, decimal revenue)> GetUserSummary(Guid userId)
    {
        var q = _db.Sales.Where(s => s.SoldByUserId == userId && s.Status == "Completed");
        var count = await q.CountAsync();
        var revenue = await q.SumAsync(s => (decimal?)s.TotalAmount) ?? 0m;
        return (count, revenue);
    }

    public async Task<(int count, decimal discount, decimal revenue)> GetTotals(DateTime from, DateTime toExclusive)
    {
        var q = _db.Sales.Where(s => s.Status == "Completed" && s.SaleDate >= from && s.SaleDate < toExclusive);
        var count = await q.CountAsync();
        var discount = await q.SumAsync(s => (decimal?)s.Discount) ?? 0m;
        var revenue = await q.SumAsync(s => (decimal?)s.TotalAmount) ?? 0m;
        return (count, discount, revenue);
    }

    public Task<List<TopBookRow>> GetTopBooks(int take) =>
        _db.SaleItems.AsNoTracking()
            .Where(i => i.Sale!.Status == "Completed")
            .GroupBy(i => new { i.BookId, i.Book!.Title })
            .Select(g => new TopBookRow(g.Key.BookId, g.Key.Title,
                g.Sum(x => x.Quantity), g.Sum(x => x.Quantity * x.UnitPrice)))
            .OrderByDescending(r => r.QuantitySold)
            .Take(take)
            .ToListAsync();
}
