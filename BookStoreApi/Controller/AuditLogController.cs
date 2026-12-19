using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BookStoreApi.BLL.DTO;
using BookStoreApi.BLL.Service;
using BookStoreApi.DAL.Model;

namespace BookStoreApi.Controllers
{
    [ApiController]
    [Route("api/auditlogs")]
    [Authorize(Roles = Roles.Admin)]
    public class AuditLogsController : ControllerBase
    {
        private readonly IAuditService _service;

        public AuditLogsController(IAuditService service)
        {
            _service = service;
        }

        
        [HttpGet]
        public async Task<ActionResult<PagedResult<ReturningAuditLogDto>>> GetAll(
            Guid? userId, string? action, DateTime? from, DateTime? to,
            int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1)
                return BadRequest("pageNumber and pageSize must be 1 or more");

            return Ok(await _service.GetPage(userId, action, from, to, pageNumber, pageSize));
        }
    }
}