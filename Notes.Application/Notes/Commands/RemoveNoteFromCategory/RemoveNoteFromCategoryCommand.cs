using MediatR;

namespace Notes.Application.Notes.Commands.RemoveNoteFromCategory
{
    public class RemoveNoteFromCategoryCommand : IRequest
    {
        public Guid NoteId { get; set; }
        public Guid CategoryId { get; set; }
        public Guid UserId { get; set; }
    }
}