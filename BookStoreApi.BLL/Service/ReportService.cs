using BookStoreApi.BLL.DTO;
using BookStoreApi.DAL.Repository;

namespace BookStoreApi.BLL.Service;

public interface IReportService
{
    Task<SalesReportDto> GetSalesReport(DateTime? from, DateTime? to);
    Task<List<TopBookDto>> GetTopBooks(int take);
}

public class ReportService : IReportService
{
    private readonly ISaleRepository _sales;
    public ReportService(ISaleRepository sales) => _sales = sales;

    public async Task<SalesReportDto> GetSalesReport(DateTime? from, DateTime? to)
    {
        var start = from ?? new DateTime(2000, 1, 1);
        var end = to ?? DateTime.UtcNow;
        var endExclusive = end.TimeOfDay == TimeSpan.Zero ? end.AddDays(1) : end;

        var (count, discount, revenue) = await _sales.GetTotals(start, endExclusive);
        return new SalesReportDto
        {
            From = start, To = end,
            TotalSales = count, TotalDiscount = discount, TotalRevenue = revenue,
            AverageSale = count == 0 ? 0 : Math.Round(revenue / count, 2)
        };
    }

    public async Task<List<TopBookDto>> GetTopBooks(int take)
    {
        if (take < 1 || take > 100) take = 10;
        var rows = await _sales.GetTopBooks(take);
        return rows.Select(r => new TopBookDto
        {
            BookId = r.BookId, Title = r.Title, QuantitySold = r.QuantitySold, Revenue = r.Revenue
        }).ToList();
    }
}
