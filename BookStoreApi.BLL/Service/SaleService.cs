using AutoMapper;
using BookStoreApi.BLL.DTO;
using BookStoreApi.DAL.EF;
using BookStoreApi.DAL.Model;
using BookStoreApi.DAL.Repository;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.BLL.Service;

public interface ISaleService
{
    Task<ReturningSaleDto> Create(CreatingSaleDto dto, Guid userId);
    Task<PagedResult<ReturningSaleDto>> GetPage(Guid userId, bool seeAll, DateTime? from, DateTime? to,
        Guid? customerId, string? status, int pageNumber, int pageSize);
    Task<ReturningSaleDto?> GetById(Guid id, Guid userId, bool seeAll);
    Task<ReturningSaleDto?> Cancel(Guid id, Guid userId);
    Task<MySalesSummaryDto> GetMySummary(Guid userId);
}

public class SaleService : ISaleService
{
    private readonly ISaleRepository _sales;
    private readonly ICustomerRepository _customers;
    private readonly IBookRepository _books;
    private readonly IStockService _stock;
    private readonly IMapper _mapper;
    private readonly IAuditService _audit;
    private readonly AppDbContext _db; // shudhu transaction khulte

    public SaleService(ISaleRepository sales, ICustomerRepository customers, IBookRepository books,
        IStockService stock, IMapper mapper, IAuditService audit, AppDbContext db)
    {
        _sales = sales;
        _customers = customers;
        _books = books;
        _stock = stock;
        _mapper = mapper;
        _audit = audit;
        _db = db;
    }

    public async Task<ReturningSaleDto> Create(CreatingSaleDto dto, Guid userId)
    {
        if (dto.Items.Count == 0) throw new BusinessException("A sale must have at least one item.");
        if (dto.Discount < 0) throw new BusinessException("Discount cannot be negative.");
        if (await _customers.GetById(dto.CustomerId) == null) throw new BusinessException("Customer not found.");

        // Same book duplicate thakle quantity jog kore nei, jate stock check thik hoy
        var lines = dto.Items.GroupBy(i => i.BookId)
            .Select(g => new { BookId = g.Key, Quantity = g.Sum(x => x.Quantity) }).ToList();

        var saleItems = new List<SaleItem>();
        decimal subtotal = 0;

        foreach (var line in lines)
        {
            if (line.Quantity < 1) throw new BusinessException("Quantity must be 1 or more.");

            var book = await _books.GetById(line.BookId);
            if (book == null) throw new BusinessException($"Book {line.BookId} does not exist.");
            if (!book.IsActive) throw new BusinessException($"Book '{book.Title}' is not active.");
            if (book.StockQuantity < line.Quantity)
                throw new BusinessException($"Not enough stock for '{book.Title}'. Available: {book.StockQuantity}, requested: {line.Quantity}.");

            // Price shobsomoy book theke, client theke na
            saleItems.Add(new SaleItem { BookId = book.BookId, Quantity = line.Quantity, UnitPrice = book.Price });
            subtotal += line.Quantity * book.Price;
        }

        if (dto.Discount > subtotal) throw new BusinessException($"Discount cannot be greater than the subtotal ({subtotal}).");

        var sale = new Sale
        {
            CustomerId = dto.CustomerId,
            SoldByUserId = userId, // JWT theke, body theke na
            SaleDate = DateTime.UtcNow,
            Discount = dto.Discount,
            TotalAmount = subtotal - dto.Discount,
            Status = "Completed",
            Items = saleItems
        };

        // Sale + stock komano = ek transaction. Error hole 'using' nijei rollback kore.
        using var tx = await _db.Database.BeginTransactionAsync();

        await _sales.AddSale(sale);
        foreach (var item in saleItems)
        {
            var ok = await _stock.DecreaseStock(item.BookId, item.Quantity, sale.SaleId);
            if (!ok) throw new BusinessException("Stock changed while saving. Nothing was saved, please try again.");
        }

        await tx.CommitAsync();

        await _audit.Log(userId, "Create", "Sale", sale.SaleId.ToString());

        var invoice = await _sales.GetById(sale.SaleId, true);
        return _mapper.Map<ReturningSaleDto>(invoice);
    }

    public async Task<PagedResult<ReturningSaleDto>> GetPage(Guid userId, bool seeAll, DateTime? from, DateTime? to,
        Guid? customerId, string? status, int pageNumber, int pageSize)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        // "to" te sudhu date dile pura din dhorbo
        DateTime? toExclusive = to == null ? null : (to.Value.TimeOfDay == TimeSpan.Zero ? to.Value.AddDays(1) : to.Value);

        // Sales Executive shudhu nijer sale dekhe, Manager/Admin shob
        Guid? onlyUser = seeAll ? null : userId;

        var (items, total) = await _sales.GetPage(onlyUser, from, toExclusive, customerId, status, pageNumber, pageSize);
        return new PagedResult<ReturningSaleDto>
        {
            Items = _mapper.Map<List<ReturningSaleDto>>(items),
            TotalCount = total, PageNumber = pageNumber, PageSize = pageSize
        };
    }

    public async Task<ReturningSaleDto?> GetById(Guid id, Guid userId, bool seeAll)
    {
        var sale = await _sales.GetById(id, true);
        if (sale == null) return null;
        if (!seeAll && sale.SoldByUserId != userId) throw new BusinessException("You can only open your own sales.", 403);

        return _mapper.Map<ReturningSaleDto>(sale);
    }

    public async Task<ReturningSaleDto?> Cancel(Guid id, Guid userId)
    {
        var sale = await _sales.GetById(id, true);
        if (sale == null) return null;
        if (sale.SoldByUserId != userId) throw new BusinessException("You can only cancel your own sales.", 403);
        if (sale.Status != "Completed") throw new BusinessException("Only a Completed sale can be cancelled.");

        using var tx = await _db.Database.BeginTransactionAsync();

        foreach (var item in sale.Items)
        {
            var ok = await _stock.IncreaseStock(item.BookId, item.Quantity, sale.SaleId); // type = Return
            if (!ok) throw new BusinessException("Could not restore stock. Nothing was changed.");
        }

        sale.Status = "Cancelled";
        await _sales.UpdateSale(sale);
        await tx.CommitAsync();

        await _audit.Log(userId, "Cancel", "Sale", id.ToString());
        return _mapper.Map<ReturningSaleDto>(sale);
    }

    public async Task<MySalesSummaryDto> GetMySummary(Guid userId)
    {
        var (count, revenue) = await _sales.GetUserSummary(userId);
        return new MySalesSummaryDto { TotalSalesCount = count, TotalRevenue = revenue };
    }
}
