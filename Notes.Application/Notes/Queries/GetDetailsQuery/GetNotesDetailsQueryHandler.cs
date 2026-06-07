using AutoMapper;
using MediatR;
using Notes.Application.Interafeces;
using Notes.Application.Notes.Queries.GetDetaildQuery;
using Notes.Domain;
using Notes.Application.Common.Exeptions;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Notes.Application.Notes.Queries.GetDetailsQuery
{
    public class GetNotesDetailsQueryHandler
        : IRequestHandler<GetNoteDetailsQuery, NoteDetailsVm>
    {
        private readonly INotesDbContext _dbContext;
        private readonly IMapper _mapper; 
        public GetNotesDetailsQueryHandler(INotesDbContext dbContext,
            IMapper mapper) =>
            (_dbContext,_mapper )= (dbContext, mapper);
        public async Task<NoteDetailsVm> Handle(GetNoteDetailsQuery request,
            CancellationToken cancellationToken)
        {
            Note? note = await _dbContext.Notes.FirstOrDefaultAsync(note => 
            note.Id == request.Id, cancellationToken);
            if(note == null || note.UserId != request.UserId)
            {
                throw new NotFoundException(nameof(Note),request.Id);
            }

            var noteVm = _mapper.Map<NoteDetailsVm>(note);
            return noteVm;
        }
    }
}
