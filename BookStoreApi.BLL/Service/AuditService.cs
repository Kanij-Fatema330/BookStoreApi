using AutoMapper;
using BookStoreApi.BLL.DTO;
using BookStoreApi.DAL.Model;
using BookStoreApi.DAL.Repository;

namespace BookStoreApi.BLL.Service
{
    public class AuditService : IAuditService
    {
        private readonly IAuditLogRepository _repo;
        private readonly IMapper _mapper;

        public AuditService(IAuditLogRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task Log(Guid userId, string action, string entityName, string? entityId)
        {
            var log = new AuditLog
            {
                AuditLogId = Guid.NewGuid(),
                UserId = userId,
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                Timestamp = DateTime.UtcNow
            };

            await _repo.AddAuditLog(log);
        }

        public async Task<PagedResult<ReturningAuditLogDto>> GetPage(
            Guid? userId, string? action, DateTime? from, DateTime? to, int pageNumber, int pageSize)
        {
            var (items, total) = await _repo.GetPage(userId, action, from, to, pageNumber, pageSize);

            return new PagedResult<ReturningAuditLogDto>
            {
                TotalCount = total,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Items = _mapper.Map<List<ReturningAuditLogDto>>(items)
            };
        }
    }
}