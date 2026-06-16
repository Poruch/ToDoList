using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notes.Application.Courses.Commands.CreateCourse;
using Notes.Application.Courses.Commands.DeleteCourse;
using Notes.Application.Courses.Commands.UpdateCourse;
using Notes.Application.Courses.Queries.GetCourseList;
using Notes.Application.Courses.Queries.GetDetailsQuery;
using Notes.WebApi.Models;

namespace Notes.WebApi.Controllers
{
    public class CourseController : BaseController
    {
        private readonly IMapper _mapper;

        public CourseController(IMapper mapper) => _mapper = mapper;

        [HttpGet]
        public async Task<ActionResult<CourseListVm>> GetAllCourses()
        {
            var query = new GetListCoursesQuery();
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<CourseListVm>> GetAllCoursesByCreator(Guid userId)
        {
            var query = new GetListCourseByCreatorQuery()
            {
                UserId = userId
            };
            var result = await Mediator.Send(query);
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<CourseDetailsVm>> GetCourseDetails(Guid id)
        {
            var query = new GetCourseDetailsQuery { Id = id};
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> CreateCourse([FromBody] CreateCourseDto courseDto)
        {
            var command = _mapper.Map<CreateCourseCommand>(courseDto);
            var courseId = await Mediator.Send(command);
            return Ok(courseId);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCourse([FromBody] UpdateCourseDto courseDto)
        {
            var command = _mapper.Map<UpdateCourseCommand>(courseDto);
            await Mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(Guid id)
        {
            var command = new DeleteCourseCommand { Id = id };
            await Mediator.Send(command);
            return NoContent();
        }
    }
}