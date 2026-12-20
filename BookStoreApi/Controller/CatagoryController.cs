using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BookStoreApi.BLL.DTO;
using BookStoreApi.BLL.Service;
using BookStoreApi.DAL.Model;

namespace BookStoreApi.Controllers
{
    [ApiController]
    [Route("api/categories")]
    [Authorize]
    public class CatagoriesController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CatagoriesController(ICategoryService service)
        {
            _service = service;
        }

        private Guid GetAdminId()
        {
            return Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }

        [HttpGet]
        public async Task<ActionResult<List<ReturningCatagoryDto>>> GetAll()
        {
            return Ok(await _service.GetAll());
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ReturningCatagoryDto>> GetById(Guid id)
        {
            var category = await _service.GetById(id);
            if (category == null) return NotFound("Category not found");
            return Ok(category);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPost]
        public async Task<ActionResult<ReturningCatagoryDto>> Create(CreatingCatagoryDto dto)
        {
            var created = await _service.AddCategory(dto, GetAdminId());
            if (created == null) return BadRequest("A category with this name already exists");

            return CreatedAtAction(nameof(GetById), new { id = created.CategoryId }, created);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdatingCatagoryDto dto)
        {
            if (await _service.GetById(id) == null) return NotFound("Category not found");

            var updated = await _service.UpdateCategory(id, dto, GetAdminId());
            if (!updated) return BadRequest("A category with this name already exists");

            return NoContent();
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (await _service.GetById(id) == null) return NotFound("Category not found");

            var deleted = await _service.Remove(id, GetAdminId());
            if (!deleted) return BadRequest("This category has books and cannot be deleted");

            return NoContent();
        }
    }
}