using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notes.Application.Tasks.Commands.CreateTask;
using Notes.Application.Tasks.Commands.DeleteTask;
using Notes.Application.Tasks.Commands.UpdateTask;
using Notes.WebApi.Models;

namespace Notes.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    [Authorize]
    public class TaskController : BaseController
    {
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Guid>> CreateTask([FromBody] CreateTaskDto dto)
        {
            var command = new CreateTaskCommand
            {
                Title = dto.Title,
                Description = dto.Description,
                Deadline = dto.Deadline,
                CourseId = dto.CourseId,
                OwnerId = UserId
            };
            return Ok(await Mediator.Send(command));
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateTask([FromBody] UpdateTaskDto dto)
        {
            var command = new UpdateTaskCommand
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                Deadline = dto.Deadline,
                OwnerId = UserId
            };
            await Mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteTask(Guid id)
        {
            var command = new DeleteTaskCommand { Id = id, OwnerId = UserId };
            await Mediator.Send(command);
            return NoContent();
        }
    }
}