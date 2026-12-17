using Microsoft.EntityFrameworkCore;
using BookStoreApi.DAL.EF;
using BookStoreApi.DAL.Model;

namespace BookStoreApi.DAL.Repository
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly AppDbContext _context;

        public AuditLogRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAuditLog(AuditLog auditLog)
        {
            await _context.AuditLogs.AddAsync(auditLog);
            await _context.SaveChangesAsync();
        }

        public async Task<(List<AuditLog> items, int total)> GetPage(
            Guid? userId, string? action, DateTime? from, DateTime? to, int pageIndex, int pageSize)
        {
            var q = _context.AuditLogs.AsQueryable();

            if (userId.HasValue)
                q = q.Where(a => a.UserId == userId.Value);

            if (!string.IsNullOrWhiteSpace(action))
                q = q.Where(a => a.Action == action);

            if (from.HasValue)
                q = q.Where(a => a.Timestamp >= from.Value);

            if (to.HasValue)
                q = q.Where(a => a.Timestamp <= to.Value);

            var total = await q.CountAsync();   

            var items = await q
                .OrderByDescending(a => a.Timestamp)   
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }
    }
}