using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notes.Application.StudentTasks.Commands.UpdateStudentTaskState;
using Notes.Domain;
using Notes.WebApi.Models;

namespace Notes.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    [Authorize]
    public class StudentTaskController : BaseController
    {
        // Студент меняет статус своего задания
        [HttpPost]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> UpdateState([FromBody] UpdateStudentTaskStateDto dto)
        {
            if (!Enum.TryParse<TaskState>(dto.State, out var state))
                return BadRequest(new { error = "Invalid state" });

            var command = new UpdateStudentTaskStateCommand
            {
                TaskItemId = dto.TaskItemId,
                State = state,
                StudentId = UserId
            };
            await Mediator.Send(command);
            return Ok();
        }
    }
}