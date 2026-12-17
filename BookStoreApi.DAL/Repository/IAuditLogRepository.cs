using BookStoreApi.DAL.Model;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStoreApi.DAL.Repository
{
    public interface IAuditLogRepository
    {
        Task AddAuditLog(AuditLog auditLog);
        Task<(List<AuditLog> items, int total)> GetPage(
             Guid? userId, string? action, DateTime? from, DateTime? to, int pageIndex, int pageSize);
    }
}
