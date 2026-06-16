using MediatR;
using Notes.Application.Interafeces;
using Notes.Domain;

namespace Notes.Application.Notes.Commands.AddNoteToCategory
{
    public class AddNoteToCategoryCommandHandler : IRequestHandler<AddNoteToCategoryCommand>
    {
        private readonly INotesDbContext _context;

        public AddNoteToCategoryCommandHandler(INotesDbContext context)
        {
            _context = context;
        }

        public async Task Handle(AddNoteToCategoryCommand request, CancellationToken cancellationToken)
        {
            var noteCategory = new NoteCategory
            {
                NoteId = request.NoteId,
                CategoryId = request.CategoryId
            };

            _context.NoteCategories.Add(noteCategory);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}