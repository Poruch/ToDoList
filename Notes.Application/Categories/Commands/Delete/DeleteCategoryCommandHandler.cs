using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;

namespace Notes.Application.Categories.Commands.DeleteCategory
{
    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand>
    {
        private readonly INotesDbContext _context;

        public DeleteCategoryCommandHandler(INotesDbContext context)
        {
            _context = context;
        }

        public async Task Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.UserId == request.UserId, cancellationToken);

            if (category == null)
                throw new Exception("Категория не найдена");

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}