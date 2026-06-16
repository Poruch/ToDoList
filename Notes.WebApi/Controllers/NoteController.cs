using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Notes.Application.Notes.Commands.AddNoteToCategory;
using Notes.Application.Notes.Commands.CreateNode;
using Notes.Application.Notes.Commands.RemoveNoteFromCategory;
using Notes.Application.Notes.Queries.GetDetaildQuery;
using Notes.Application.Notes.Queries.GetDetailsQuery;
using Notes.Application.Notes.Queries.GetNoteList;
using Notes.WebApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace Notes.WebApi.Controllers
{
    public class NoteController : BaseController
    {
        private IMapper _mapper;
        public NoteController(IMapper mapper) => _mapper = mapper;

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<NoteListVm>> GetAllNotes([FromQuery] Guid? categoryId = null)
        {
            var query = new GetListNotesQuery
            {
                UserId = UserId,
            };
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<NoteDetailsVm>> GetNoteDetails(Guid id)
        {
            var query = new GetNoteDetailsQuery
            {
                Id = id,
                UserId = UserId
            };
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Guid>> CreateNote([FromBody] CreateNoteDto noteDto)
        {
            var command = _mapper.Map<CreateNoteCommand>(noteDto);
            command.UserId = UserId;
            var noteId = await Mediator.Send(command);
            return Ok(noteId);
        }

        [HttpPut]
        [Authorize]
        public async Task<IActionResult> UpdateNote([FromBody] UpdateNoteDto noteDto)
        {
            var command = _mapper.Map<UpdateNoteCommand>(noteDto);
            command.UserId = UserId;
            await Mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteNote(Guid id)
        {
            var command = new DeleteNoteCommand
            {
                Id = id,
                UserId = UserId
            };
            await Mediator.Send(command);
            return NoContent();
        }

        // Привязать заметку к категории
        [HttpPost("{noteId}/categories/{categoryId}")]
        [Authorize]
        public async Task<IActionResult> AddToCategory(Guid noteId, Guid categoryId)
        {
            var command = new AddNoteToCategoryCommand
            {
                NoteId = noteId,
                CategoryId = categoryId,
                UserId = UserId
            };
            await Mediator.Send(command);
            return Ok();
        }

        // Отвязать заметку от категории
        [HttpDelete("{noteId}/categories/{categoryId}")]
        [Authorize]
        public async Task<IActionResult> RemoveFromCategory(Guid noteId, Guid categoryId)
        {
            var command = new RemoveNoteFromCategoryCommand
            {
                NoteId = noteId,
                CategoryId = categoryId,
                UserId = UserId
            };
            await Mediator.Send(command);
            return Ok();
        }
    }
}