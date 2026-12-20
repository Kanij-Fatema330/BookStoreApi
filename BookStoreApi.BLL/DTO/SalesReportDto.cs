namespace BookStoreApi.BLL.DTO;


public class SalesReportDto
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public int TotalSales { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal AverageSale { get; set; }
}
