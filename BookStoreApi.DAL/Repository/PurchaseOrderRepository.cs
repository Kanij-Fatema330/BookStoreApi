using BookStoreApi.DAL.EF;
using BookStoreApi.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.DAL.Repository;

public interface IPurchaseOrderRepository
{
    Task<PurchaseOrder> AddOrder(PurchaseOrder order);
    Task<PurchaseOrder> UpdateOrder(PurchaseOrder order);
    Task<PurchaseOrder?> GetById(Guid id, bool withItems);
    Task<(List<PurchaseOrder> items, int total)> GetPage(string? status, Guid? supplierId, int pageNumber, int pageSize);
}

public class PurchaseOrderRepository : IPurchaseOrderRepository
{
    private readonly AppDbContext _db;
    public PurchaseOrderRepository(AppDbContext db) => _db = db;

    // Items are part of the order graph, so they are saved together with it
    public async Task<PurchaseOrder> AddOrder(PurchaseOrder order)
    {
        _db.PurchaseOrders.Add(order);
        await _db.SaveChangesAsync();
        return order;
    }

    public async Task<PurchaseOrder> UpdateOrder(PurchaseOrder order)
    {
        _db.PurchaseOrders.Update(order);
        await _db.SaveChangesAsync();
        return order;
    }

    public Task<PurchaseOrder?> GetById(Guid id, bool withItems)
    {
        var q = _db.PurchaseOrders.Include(o => o.Supplier).AsQueryable();
        if (withItems) q = q.Include(o => o.Items).ThenInclude(i => i.Book);
        return q.FirstOrDefaultAsync(o => o.PurchaseOrderId == id);
    }

    public async Task<(List<PurchaseOrder> items, int total)> GetPage(string? status, Guid? supplierId, int pageNumber, int pageSize)
    {
        var q = _db.PurchaseOrders.AsNoTracking()
            .Include(o => o.Supplier)
            .Include(o => o.Items).ThenInclude(i => i.Book)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status)) q = q.Where(o => o.Status == status);
        if (supplierId.HasValue) q = q.Where(o => o.SupplierId == supplierId.Value);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(o => o.OrderDate)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }
}
