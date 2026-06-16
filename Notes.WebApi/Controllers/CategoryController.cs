using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notes.Application.Categories.Commands.CreateCategory;
using Notes.Application.Categories.Commands.DeleteCategory;
using Notes.Application.Categories.Queries.GetCategories;

namespace Notes.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    [Authorize]
    public class CategoryController : BaseController
    {
        private IMediator _mediator;
        protected IMediator Mediator => _mediator ??= HttpContext.RequestServices.GetService<IMediator>();

        [HttpGet]
        public async Task<ActionResult<List<CategoryVm>>> GetAllCategories()
        {
            var query = new GetCategoriesQuery { UserId = UserId };
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> CreateCategory([FromBody] CreateCategoryDto dto)
        {
            var command = new CreateCategoryCommand
            {
                Name = dto.Name,
                Description = dto.Description,
                UserId = UserId
            };
            var categoryId = await Mediator.Send(command);
            return Ok(categoryId);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(Guid id)
        {
            var command = new DeleteCategoryCommand
            {
                Id = id,
                UserId = UserId
            };
            await Mediator.Send(command);
            return NoContent();
        }
    }

    public class CreateCategoryDto
    {
        public string Name { get; set; } = "";
        public string? Description { get; set; }
    }
}