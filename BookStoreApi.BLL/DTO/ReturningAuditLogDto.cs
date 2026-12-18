using System;
using System.Collections.Generic;
using System.Text;

namespace BookStoreApi.BLL.DTO
{
    public class ReturningAuditLogDto
    {
        public Guid AuditLogId { get; set; }
        public Guid UserId { get; set; }
        public string Action { get; set; } 
        public string EntityName { get; set; } 
        public string? EntityId { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
