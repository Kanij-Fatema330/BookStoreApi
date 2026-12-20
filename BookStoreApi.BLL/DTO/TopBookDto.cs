namespace BookStoreApi.BLL.DTO;


public class TopBookDto
{
    public Guid BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal Revenue { get; set; }
}
