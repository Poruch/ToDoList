using MediatR;

namespace Notes.Application.Notes.Commands.AddNoteToCategory
{
    public class AddNoteToCategoryCommand : IRequest
    {
        public Guid NoteId { get; set; }
        public Guid CategoryId { get; set; }
        public Guid UserId { get; set; }
    }
}