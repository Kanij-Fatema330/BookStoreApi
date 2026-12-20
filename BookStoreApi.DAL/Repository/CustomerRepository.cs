using BookStoreApi.DAL.EF;
using BookStoreApi.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.DAL.Repository;

public interface ICustomerRepository
{
    Task<Customer> AddCustomer(Customer customer);
    Task<Customer> UpdateCustomer(Customer customer);
    Task<bool> Remove(Customer customer);
    Task<Customer?> GetById(Guid id);
    Task<(List<Customer> items, int total)> GetPage(string? search, int pageNumber, int pageSize);
    Task<bool> HasSales(Guid customerId);
}

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _db;
    public CustomerRepository(AppDbContext db) => _db = db;

    public async Task<Customer> AddCustomer(Customer customer)
    {
        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();
        return customer;
    }

    public async Task<Customer> UpdateCustomer(Customer customer)
    {
        _db.Customers.Update(customer);
        await _db.SaveChangesAsync();
        return customer;
    }

    public async Task<bool> Remove(Customer customer)
    {
        _db.Customers.Remove(customer);
        return await _db.SaveChangesAsync() > 0;
    }

    public Task<Customer?> GetById(Guid id) =>
        _db.Customers.FirstOrDefaultAsync(c => c.CustomerId == id);

    public async Task<(List<Customer> items, int total)> GetPage(string? search, int pageNumber, int pageSize)
    {
        var q = _db.Customers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(c => c.FullName.Contains(search) || c.Phone.Contains(search));

        var total = await q.CountAsync();
        var items = await q.OrderBy(c => c.FullName)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }

    public Task<bool> HasSales(Guid customerId) =>
        _db.Sales.AnyAsync(s => s.CustomerId == customerId);
}
