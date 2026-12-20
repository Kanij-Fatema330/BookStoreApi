namespace BookStoreApi.BLL.DTO;


public class ReturningPurchaseOrderItemDto
{
    public Guid PurchaseOrderItemId { get; set; }
    public Guid BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
}
