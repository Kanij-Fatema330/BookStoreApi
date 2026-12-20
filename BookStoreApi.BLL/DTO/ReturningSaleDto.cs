namespace BookStoreApi.BLL.DTO;


public class ReturningSaleDto
{
    public Guid SaleId { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public Guid SoldByUserId { get; set; }
    public DateTime SaleDate { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<ReturningSaleItemDto> Items { get; set; } = new();
}
