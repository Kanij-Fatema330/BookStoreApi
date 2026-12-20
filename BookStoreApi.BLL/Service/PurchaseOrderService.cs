using AutoMapper;
using BookStoreApi.BLL.DTO;
using BookStoreApi.DAL.EF;
using BookStoreApi.DAL.Model;
using BookStoreApi.DAL.Repository;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.BLL.Service;

public interface IPurchaseOrderService
{
    Task<ReturningPurchaseOrderDto> Create(CreatingPurchaseOrderDto dto, Guid managerId);
    Task<ReturningPurchaseOrderDto?> GetById(Guid id);
    Task<PagedResult<ReturningPurchaseOrderDto>> GetPage(string? status, Guid? supplierId, int pageNumber, int pageSize);
    Task<ReturningPurchaseOrderDto?> Receive(Guid id, Guid managerId);
    Task<ReturningPurchaseOrderDto?> Cancel(Guid id, Guid managerId);
}

public class PurchaseOrderService : IPurchaseOrderService
{
    private readonly IPurchaseOrderRepository _orders;
    private readonly ISupplierRepository _suppliers;
    private readonly IBookRepository _books;
    private readonly IStockService _stock;
    private readonly IMapper _mapper;
    private readonly IAuditService _audit;
    private readonly AppDbContext _db; // shudhu transaction khulte

    public PurchaseOrderService(IPurchaseOrderRepository orders, ISupplierRepository suppliers, IBookRepository books,
        IStockService stock, IMapper mapper, IAuditService audit, AppDbContext db)
    {
        _orders = orders;
        _suppliers = suppliers;
        _books = books;
        _stock = stock;
        _mapper = mapper;
        _audit = audit;
        _db = db;
    }

    public async Task<ReturningPurchaseOrderDto> Create(CreatingPurchaseOrderDto dto, Guid managerId)
    {
        if (dto.Items.Count == 0) throw new BusinessException("An order needs at least one item.");
        if (await _suppliers.GetById(dto.SupplierId) == null) throw new BusinessException("Supplier not found.");

        foreach (var item in dto.Items)
        {
            var book = await _books.GetById(item.BookId);
            if (book == null) throw new BusinessException($"Book {item.BookId} not found.");
            if (!book.IsActive) throw new BusinessException($"Book '{book.Title}' is inactive.");
        }

        var order = _mapper.Map<PurchaseOrder>(dto);
        order.CreatedByUserId = managerId;
        order.OrderDate = DateTime.UtcNow;
        order.Status = "Pending";
        order.TotalAmount = order.Items.Sum(i => i.Quantity * i.UnitCost); // service hisab kore

        await _orders.AddOrder(order);
        await _audit.Log(managerId, "Create", "PurchaseOrder", order.PurchaseOrderId.ToString());

        var full = await _orders.GetById(order.PurchaseOrderId, true);
        return _mapper.Map<ReturningPurchaseOrderDto>(full);
    }

    public async Task<ReturningPurchaseOrderDto?> GetById(Guid id)
    {
        var order = await _orders.GetById(id, true);
        return order == null ? null : _mapper.Map<ReturningPurchaseOrderDto>(order);
    }

    public async Task<PagedResult<ReturningPurchaseOrderDto>> GetPage(string? status, Guid? supplierId, int pageNumber, int pageSize)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var (items, total) = await _orders.GetPage(status, supplierId, pageNumber, pageSize);
        return new PagedResult<ReturningPurchaseOrderDto>
        {
            Items = _mapper.Map<List<ReturningPurchaseOrderDto>>(items),
            TotalCount = total, PageNumber = pageNumber, PageSize = pageSize
        };
    }

    public async Task<ReturningPurchaseOrderDto?> Receive(Guid id, Guid managerId)
    {
        var order = await _orders.GetById(id, true);
        if (order == null) return null;
        if (order.Status == "Received") throw new BusinessException("This order was already received.");
        if (order.Status == "Cancelled") throw new BusinessException("A cancelled order cannot be received.");

        // Stock barano + StockMovement + status = ek transaction. Error hole 'using' nijei rollback kore.
        using var tx = await _db.Database.BeginTransactionAsync();

        foreach (var item in order.Items)
        {
            var ok = await _stock.IncreaseStock(item.BookId, item.Quantity, order.PurchaseOrderId, "PurchaseIn");
            if (!ok) throw new BusinessException("Could not update stock. Nothing was changed.");
        }

        order.Status = "Received";
        await _orders.UpdateOrder(order);
        await tx.CommitAsync();

        await _audit.Log(managerId, "Receive", "PurchaseOrder", id.ToString());
        return _mapper.Map<ReturningPurchaseOrderDto>(order);
    }

    public async Task<ReturningPurchaseOrderDto?> Cancel(Guid id, Guid managerId)
    {
        var order = await _orders.GetById(id, true);
        if (order == null) return null;
        if (order.Status != "Pending") throw new BusinessException($"Only a Pending order can be cancelled. This order is {order.Status}.");

        order.Status = "Cancelled";
        await _orders.UpdateOrder(order);
        await _audit.Log(managerId, "Cancel", "PurchaseOrder", id.ToString());
        return _mapper.Map<ReturningPurchaseOrderDto>(order);
    }
}
