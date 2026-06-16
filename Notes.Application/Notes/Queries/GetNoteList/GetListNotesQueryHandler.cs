using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Common.Exeptions;
using Notes.Application.Interafeces;
using Notes.Application.Notes.Queries.GetDetailsQuery;
using Notes.Domain;
using Notes.WebApi.Models;

namespace Notes.Application.Notes.Queries.GetNoteList
{
    public class GetListNotesQueryHandler
        : IRequestHandler<GetListNotesQuery, NoteListVm>
    {

        private readonly INotesDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetListNotesQueryHandler(INotesDbContext dbContext,
            IMapper mapper) =>
            (_dbContext, _mapper) = (dbContext, mapper);
        public async Task<NoteListVm> Handle(GetListNotesQuery request,
            CancellationToken cancellationToken)
        {
            var notes = await _dbContext.Notes
                .Where(n => n.UserId == request.UserId)
                .Include(n => n.NoteCategories)          // ← Подгружаем связи
                    .ThenInclude(nc => nc.Category)      // ← Подгружаем сами категории
                .OrderByDescending(n => n.Id)
                .ToListAsync(cancellationToken);

            return new NoteListVm
            {
                Notes = notes.Select(n => new NoteListItemVm
                {
                    Id = n.Id,
                    Title = n.Title,
                    Details = n.Details,
                    // ✅ Маппим категории
                    Categories = n.NoteCategories
                        .Where(nc => nc.Category != null)
                        .Select(nc => new CategoryBriefVm
                        {
                            Id = nc.Category!.Id,
                            Name = nc.Category.Name
                        }).ToList()
                }).ToList()
            };
        }

    }
}
