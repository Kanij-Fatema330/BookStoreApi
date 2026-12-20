using BookStoreApi.DAL.EF;
using BookStoreApi.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.DAL.Repository;

public interface ISupplierRepository
{
    Task<Supplier> AddSupplier(Supplier supplier);
    Task<Supplier> UpdateSupplier(Supplier supplier);
    Task<bool> Remove(Supplier supplier);
    Task<Supplier?> GetById(Guid id);
    Task<(List<Supplier> items, int total)> GetPage(string? name, int pageNumber, int pageSize);
    Task<bool> HasOrders(Guid supplierId);
}

public class SupplierRepository : ISupplierRepository
{
    private readonly AppDbContext _db;
    public SupplierRepository(AppDbContext db) => _db = db;

    public async Task<Supplier> AddSupplier(Supplier supplier)
    {
        _db.Suppliers.Add(supplier);
        await _db.SaveChangesAsync();
        return supplier;
    }

    public async Task<Supplier> UpdateSupplier(Supplier supplier)
    {
        _db.Suppliers.Update(supplier);
        await _db.SaveChangesAsync();
        return supplier;
    }

    public async Task<bool> Remove(Supplier supplier)
    {
        _db.Suppliers.Remove(supplier);
        return await _db.SaveChangesAsync() > 0;
    }

    public Task<Supplier?> GetById(Guid id) =>
        _db.Suppliers.FirstOrDefaultAsync(s => s.SupplierId == id);

    public async Task<(List<Supplier> items, int total)> GetPage(string? name, int pageNumber, int pageSize)
    {
        var q = _db.Suppliers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(name)) q = q.Where(s => s.Name.Contains(name));

        var total = await q.CountAsync();
        var items = await q.OrderBy(s => s.Name)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }

    public Task<bool> HasOrders(Guid supplierId) =>
        _db.PurchaseOrders.AnyAsync(o => o.SupplierId == supplierId);
}
