namespace BookStoreApi.BLL.DTO;


public class ReturningBookDto
{
    public Guid BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public int ReorderLevel { get; set; }
    public bool IsActive { get; set; }
    public Guid CatagoryId { get; set; }
    public string CatagoryName { get; set; } = string.Empty;
}
