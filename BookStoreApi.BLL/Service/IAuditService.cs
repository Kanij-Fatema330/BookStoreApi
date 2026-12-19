using BookStoreApi.BLL.DTO;

namespace BookStoreApi.BLL.Service
{
    public interface IAuditService
    {
        Task Log(Guid userId, string action, string entityName, string? entityId);

        Task<PagedResult<ReturningAuditLogDto>> GetPage(
            Guid? userId, string? action, DateTime? from, DateTime? to, int pageNumber, int pageSize);
    }
}