using AutoMapper;
using BookStoreApi.BLL.DTO;
using BookStoreApi.DAL.Model;
using BookStoreApi.DAL.Repository;

namespace BookStoreApi.BLL.Service;

public interface ISupplierService
{
    Task<PagedResult<ReturningSupplierDto>> GetPage(string? name, int pageNumber, int pageSize);
    Task<ReturningSupplierDto?> GetById(Guid id);
    Task<ReturningSupplierDto> Create(CreatingSupplierDto dto, Guid managerId);
    Task<ReturningSupplierDto?> Update(Guid id, UpdatingSupplierDto dto, Guid managerId);
    Task<bool> Remove(Guid id, Guid managerId); // false = pawa jayni
}

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _suppliers;
    private readonly IMapper _mapper;
    private readonly IAuditService _audit;

    public SupplierService(ISupplierRepository suppliers, IMapper mapper, IAuditService audit)
    {
        _suppliers = suppliers;
        _mapper = mapper;
        _audit = audit;
    }

    public async Task<PagedResult<ReturningSupplierDto>> GetPage(string? name, int pageNumber, int pageSize)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var (items, total) = await _suppliers.GetPage(name, pageNumber, pageSize);
        return new PagedResult<ReturningSupplierDto>
        {
            Items = _mapper.Map<List<ReturningSupplierDto>>(items),
            TotalCount = total, PageNumber = pageNumber, PageSize = pageSize
        };
    }

    public async Task<ReturningSupplierDto?> GetById(Guid id)
    {
        var supplier = await _suppliers.GetById(id);
        return supplier == null ? null : _mapper.Map<ReturningSupplierDto>(supplier);
    }

    public async Task<ReturningSupplierDto> Create(CreatingSupplierDto dto, Guid managerId)
    {
        var supplier = _mapper.Map<Supplier>(dto);
        await _suppliers.AddSupplier(supplier);
        await _audit.Log(managerId, "Create", "Supplier", supplier.SupplierId.ToString());
        return _mapper.Map<ReturningSupplierDto>(supplier);
    }

    public async Task<ReturningSupplierDto?> Update(Guid id, UpdatingSupplierDto dto, Guid managerId)
    {
        var supplier = await _suppliers.GetById(id);
        if (supplier == null) return null;

        _mapper.Map(dto, supplier);
        await _suppliers.UpdateSupplier(supplier);
        await _audit.Log(managerId, "Update", "Supplier", id.ToString());
        return _mapper.Map<ReturningSupplierDto>(supplier);
    }

    public async Task<bool> Remove(Guid id, Guid managerId)
    {
        var supplier = await _suppliers.GetById(id);
        if (supplier == null) return false;
        if (await _suppliers.HasOrders(id)) throw new BusinessException("This supplier has purchase orders and cannot be deleted.");

        await _suppliers.Remove(supplier);
        await _audit.Log(managerId, "Delete", "Supplier", id.ToString());
        return true;
    }
}
