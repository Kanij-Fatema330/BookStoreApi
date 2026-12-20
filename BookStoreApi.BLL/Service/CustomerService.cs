using AutoMapper;
using BookStoreApi.BLL.DTO;
using BookStoreApi.DAL.Model;
using BookStoreApi.DAL.Repository;

namespace BookStoreApi.BLL.Service;

public interface ICustomerService
{
    Task<PagedResult<ReturningCustomerDto>> GetPage(string? search, int pageNumber, int pageSize);
    Task<ReturningCustomerDto?> GetById(Guid id);
    Task<ReturningCustomerDto> Create(CreatingCustomerDto dto, Guid userId);
    Task<ReturningCustomerDto?> Update(Guid id, UpdatingCustomerDto dto, Guid userId);
    Task<bool> Remove(Guid id, Guid userId); // false = pawa jayni
}

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customers;
    private readonly IMapper _mapper;
    private readonly IAuditService _audit;

    public CustomerService(ICustomerRepository customers, IMapper mapper, IAuditService audit)
    {
        _customers = customers;
        _mapper = mapper;
        _audit = audit;
    }

    public async Task<PagedResult<ReturningCustomerDto>> GetPage(string? search, int pageNumber, int pageSize)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var (items, total) = await _customers.GetPage(search, pageNumber, pageSize);
        return new PagedResult<ReturningCustomerDto>
        {
            Items = _mapper.Map<List<ReturningCustomerDto>>(items),
            TotalCount = total, PageNumber = pageNumber, PageSize = pageSize
        };
    }

    public async Task<ReturningCustomerDto?> GetById(Guid id)
    {
        var customer = await _customers.GetById(id);
        return customer == null ? null : _mapper.Map<ReturningCustomerDto>(customer);
    }

    public async Task<ReturningCustomerDto> Create(CreatingCustomerDto dto, Guid userId)
    {
        var customer = _mapper.Map<Customer>(dto);
        await _customers.AddCustomer(customer);
        await _audit.Log(userId, "Create", "Customer", customer.CustomerId.ToString());
        return _mapper.Map<ReturningCustomerDto>(customer);
    }

    public async Task<ReturningCustomerDto?> Update(Guid id, UpdatingCustomerDto dto, Guid userId)
    {
        var customer = await _customers.GetById(id);
        if (customer == null) return null;

        _mapper.Map(dto, customer);
        await _customers.UpdateCustomer(customer);
        await _audit.Log(userId, "Update", "Customer", id.ToString());
        return _mapper.Map<ReturningCustomerDto>(customer);
    }

    public async Task<bool> Remove(Guid id, Guid userId)
    {
        var customer = await _customers.GetById(id);
        if (customer == null) return false;
        if (await _customers.HasSales(id)) throw new BusinessException("This customer has sales and cannot be deleted.");

        await _customers.Remove(customer);
        await _audit.Log(userId, "Delete", "Customer", id.ToString());
        return true;
    }
}
