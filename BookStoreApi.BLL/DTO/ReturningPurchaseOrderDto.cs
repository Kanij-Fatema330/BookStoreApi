namespace BookStoreApi.BLL.DTO;


public class ReturningPurchaseOrderDto
{
    public Guid PurchaseOrderId { get; set; }
    public Guid SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public Guid CreatedByUserId { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public List<ReturningPurchaseOrderItemDto> Items { get; set; } = new();
}
