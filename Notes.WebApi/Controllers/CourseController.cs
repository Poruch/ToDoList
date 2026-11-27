using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notes.Application.Courses.Commands.CreateCourse;
using Notes.Application.Courses.Commands.DeleteCourse;
using Notes.Application.Courses.Commands.UpdateCourse;
using Notes.Application.Courses.Queries.GetCourseDetails;
using Notes.Application.Courses.Queries.GetCourseList;
using Notes.Application.Courses.Queries.GetDetailsQuery;
using Notes.Application.StudentCourses.Queries.GetStudentsByCourse;
using Notes.WebApi.Models;

namespace Notes.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    [Authorize]
    public class CourseController : BaseController
    {
        [HttpGet]
        public async Task<ActionResult<CourseListVm>> GetAllCourses()
        {
            var query = new GetCourseListQuery
            {
                UserId = UserId,
                IsAdmin = User.IsInRole("Admin")
            };
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CourseDetailsVm>> GetCourseDetails(
            Guid id,
            [FromQuery] string? sortOrder = null,
            [FromQuery] string? statusFilter = null)
        {
            var query = new GetCourseDetailsQuery
            {
                CourseId = id,
                UserId = UserId,
                IsAdmin = User.IsInRole("Admin"),
                SortOrder = sortOrder,
                StatusFilter = statusFilter
            };
            return Ok(await Mediator.Send(query));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Guid>> CreateCourse([FromBody] CreateCourseDto dto)
        {
            var command = new CreateCourseCommand
            {
                Name = dto.Name,
                Description = dto.Description,
                ProfessorName = dto.ProfessorName,
                OwnerId = UserId
            };
            return Ok(await Mediator.Send(command));
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCourse([FromBody] UpdateCourseDto dto)
        {
            var command = new UpdateCourseCommand
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                ProfessorName = dto.ProfessorName,
                OwnerId = UserId
            };
            await Mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCourse(Guid id)
        {
            var command = new DeleteCourseCommand { Id = id, OwnerId = UserId };
            await Mediator.Send(command);
            return NoContent();
        }

        [HttpGet("{courseId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<AssignedStudentVm>>> GetStudentsByCourse(Guid courseId)
        {
            var query = new GetStudentsByCourseQuery
            {
                CourseId = courseId,
                OwnerId = UserId
            };

            var result = await Mediator.Send(query);
            return Ok(result);
        }
    }
}