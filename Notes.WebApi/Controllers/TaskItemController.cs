using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notes.Application.TaskItems.Commands.CreateTaskItem;
using Notes.Application.TaskItems.Commands.DeleteTaskItem;
using Notes.Application.TaskItems.Commands.UpdateTaskItem;
using Notes.Application.TaskItems.Queries.GetDetailsQuery;
using Notes.Application.TaskItems.Queries.GetTaskItemList;
using Notes.WebApi.Models;

namespace Notes.WebApi.Controllers
{
    public class TaskItemController : BaseController
    {
        private readonly IMapper _mapper;

        public TaskItemController(IMapper mapper) => _mapper = mapper;

        [HttpGet]
        public async Task<ActionResult<TaskItemListVm>> GetAllTasks([FromQuery] Guid courseId)
        {
            var query = new GetListTaskItemsQuery
            {
                CourseId = courseId
            };
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskItemDetailsVm>> GetTaskDetails(Guid id)
        {
            var query = new GetTaskItemDetailsQuery { Id = id };
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> CreateTask([FromBody] CreateTaskDto taskDto)
        {
            var command = _mapper.Map<CreateTaskItemCommand>(taskDto);
            var taskId = await Mediator.Send(command);
            return Ok(taskId);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateTask([FromBody] UpdateTaskDto taskDto)
        {
            var command = _mapper.Map<UpdateTaskItemCommand>(taskDto);
            await Mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(Guid id)
        {
            var command = new DeleteTaskItemCommand { Id = id };
            await Mediator.Send(command);
            return NoContent();
        }
    }
}