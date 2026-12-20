namespace BookStoreApi.BLL.DTO;


public class ReturningStockMovementDto
{
    public Guid StockMovementId { get; set; }
    public Guid BookId { get; set; }
    public string Type { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public DateTime Date { get; set; }
    public Guid ReferenceId { get; set; }
}
