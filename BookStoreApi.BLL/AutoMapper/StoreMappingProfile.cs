using AutoMapper;
using BookStoreApi.BLL.DTO;
using BookStoreApi.DAL.Model;

namespace BookStoreApi.BLL.Mapping;

// Manager + Sales er shob mapping ekhane. Kanij er MappingProfile ta chhui nai.
public class StoreMappingProfile : Profile
{
    public StoreMappingProfile()
    {
        // ----- Manager -----
        CreateMap<CreatingBookDto, Book>();
        CreateMap<UpdatingBookDto, Book>();
        CreateMap<Book, ReturningBookDto>()
            .ForMember(d => d.CatagoryName, o => o.MapFrom(s => s.Catagory!.CatagoryName));

        CreateMap<CreatingSupplierDto, Supplier>();
        CreateMap<UpdatingSupplierDto, Supplier>();
        CreateMap<Supplier, ReturningSupplierDto>();

        CreateMap<CreatingPurchaseOrderItemDto, PurchaseOrderItem>();
        CreateMap<CreatingPurchaseOrderDto, PurchaseOrder>();
        CreateMap<PurchaseOrderItem, ReturningPurchaseOrderItemDto>()
            .ForMember(d => d.BookTitle, o => o.MapFrom(s => s.Book!.Title));
        CreateMap<PurchaseOrder, ReturningPurchaseOrderDto>()
            .ForMember(d => d.SupplierName, o => o.MapFrom(s => s.Supplier!.Name));

        CreateMap<StockMovement, ReturningStockMovementDto>();

        // ----- Sales -----
        CreateMap<CreatingCustomerDto, Customer>();
        CreateMap<UpdatingCustomerDto, Customer>();
        CreateMap<Customer, ReturningCustomerDto>();

        CreateMap<SaleItem, ReturningSaleItemDto>()
            .ForMember(d => d.BookTitle, o => o.MapFrom(s => s.Book!.Title))
            .ForMember(d => d.LineTotal, o => o.MapFrom(s => s.Quantity * s.UnitPrice));
        CreateMap<Sale, ReturningSaleDto>()
            .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer!.FullName))
            .ForMember(d => d.Subtotal, o => o.MapFrom(s => s.TotalAmount + s.Discount));
    }
}
