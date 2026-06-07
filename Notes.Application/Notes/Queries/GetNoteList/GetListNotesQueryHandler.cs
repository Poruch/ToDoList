using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Common.Exeptions;
using Notes.Application.Interafeces;
using Notes.Application.Notes.Queries.GetDetailsQuery;
using Notes.Domain;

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
            var notes = await _dbContext.Notes.Where(note => note.UserId == request.UserId)
                .ProjectTo<NoteLookupDto>(_mapper.ConfigurationProvider)
                .ToListAsync();           

            
            return new NoteListVm() { Notes = notes};
        }

    }
}
