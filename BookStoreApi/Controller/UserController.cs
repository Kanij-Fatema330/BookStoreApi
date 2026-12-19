using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BookStoreApi.BLL.DTO;
using BookStoreApi.BLL.Service;
using BookStoreApi.DAL.Model;

namespace BookStoreApi.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize(Roles = Roles.Admin)]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;

        public UsersController(IUserService service)
        {
            _service = service;
        }

        private Guid GetAdminId()
        {
            return Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<ReturningUserDto>>> GetAll(
            string? role, bool? isActive, int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1)
                return BadRequest("pageNumber and pageSize must be 1 or more");

            return Ok(await _service.GetPage(role, isActive, pageNumber, pageSize));
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ReturningUserDto>> GetById(Guid id)
        {
            var user = await _service.GetById(id);
            if (user == null) return NotFound("User not found");         
            return Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<ReturningUserDto>> Create(CreatingUserDto dto)
        {
            var created = await _service.AddUser(dto, GetAdminId());
            if (created == null)
                return BadRequest("Email already in use or role is invalid");   

            return CreatedAtAction(nameof(GetById), new { id = created.UserId }, created);   
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdatingUserDto dto)
        {
            if (await _service.GetById(id) == null) return NotFound("User not found");  

            var updated = await _service.UpdateUser(id, dto, GetAdminId());
            if (!updated) return BadRequest("Email already in use or role is invalid");  

            return NoContent();                                                         
        }

        [HttpPut("{id:guid}/activate")]
        public async Task<IActionResult> Activate(Guid id)
        {
            if (await _service.GetById(id) == null) return NotFound("User not found");

            await _service.SetActive(id, true, GetAdminId());
            return NoContent();
        }

        [HttpPut("{id:guid}/deactivate")]
        public async Task<IActionResult> Deactivate(Guid id)
        {
            if (await _service.GetById(id) == null) return NotFound("User not found");

            var done = await _service.SetActive(id, false, GetAdminId());
            if (!done) return BadRequest("You cannot deactivate your own account");

            return NoContent();
        }

        [HttpPut("{id:guid}/reset-password")]
        public async Task<IActionResult> ResetPassword(Guid id, ResetPasswordDto dto)
        {
            if (await _service.GetById(id) == null) return NotFound("User not found");

            await _service.ResetPassword(id, dto.NewPassword, GetAdminId());
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (await _service.GetById(id) == null) return NotFound("User not found");

            var deleted = await _service.Remove(id, GetAdminId());
            if (!deleted) return BadRequest("You cannot delete your own account");

            return NoContent();
        }
    }
}