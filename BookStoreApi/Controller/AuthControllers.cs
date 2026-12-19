using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BookStoreApi.BLL.DTO;
using BookStoreApi.BLL.Service;

namespace BookStoreApi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login(LoginDto dto)
        {
            var result = await _service.Login(dto);
            if (result == null)
                return Unauthorized("Invalid email or password");   

            return Ok(result);                                       
        }
        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<ReturningUserDto>> Me()
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var me = await _service.GetMe(userId);
            if (me == null) return NotFound();

            return Ok(me);
        }
    }
}