using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;

namespace Notes.Application.Notes.Commands.RemoveNoteFromCategory
{
    public class RemoveNoteFromCategoryCommandHandler : IRequestHandler<RemoveNoteFromCategoryCommand>
    {
        private readonly INotesDbContext _context;

        public RemoveNoteFromCategoryCommandHandler(INotesDbContext context)
        {
            _context = context;
        }

        public async Task Handle(RemoveNoteFromCategoryCommand request, CancellationToken cancellationToken)
        {
            var noteCategory = await _context.NoteCategories
                .FirstOrDefaultAsync(nc => nc.NoteId == request.NoteId && nc.CategoryId == request.CategoryId, cancellationToken);

            if (noteCategory != null)
            {
                _context.NoteCategories.Remove(noteCategory);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}