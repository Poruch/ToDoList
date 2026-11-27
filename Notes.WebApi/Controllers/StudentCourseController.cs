using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notes.Application.StudentCourses.Commands.AssignCourseToStudent;
using Notes.Application.StudentCourses.Commands.RemoveStudentFromCourse;
using Notes.WebApi.Models;

namespace Notes.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    [Authorize]
    public class StudentCourseController : BaseController
    {
        // Админ назначает курс студенту
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Assign([FromBody] AssignStudentDto dto)
        {
            var command = new AssignCourseToStudentCommand
            {
                CourseId = dto.CourseId,
                StudentId = dto.StudentId,
                OwnerId = UserId
            };
            await Mediator.Send(command);
            return Ok();
        }

        // Админ убирает студента с курса
        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Remove([FromQuery] Guid courseId, [FromQuery] Guid studentId)
        {
            var command = new RemoveStudentFromCourseCommand
            {
                CourseId = courseId,
                StudentId = studentId,
                OwnerId = UserId
            };
            await Mediator.Send(command);
            return NoContent();
        }
    }
}