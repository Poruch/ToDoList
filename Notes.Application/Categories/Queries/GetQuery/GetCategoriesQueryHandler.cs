using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;

namespace Notes.Application.Categories.Queries.GetCategories
{
    public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, List<CategoryVm>>
    {
        private readonly INotesDbContext _context;

        public GetCategoriesQueryHandler(INotesDbContext context)
        {
            _context = context;
        }

        public async Task<List<CategoryVm>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
        {
            return await _context.Categories
                .Where(c => c.UserId == request.UserId)
                .Select(c => new CategoryVm
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    NotesCount = c.NoteCategories.Count
                })
                .ToListAsync(cancellationToken);
        }
    }
}