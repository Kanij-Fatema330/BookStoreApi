namespace BookStoreApi.BLL.DTO;


public class ReturningSaleItemDto
{
    public Guid SaleItemId { get; set; }
    public Guid BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
