using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Common.Exeptions;
using Notes.Application.Interafeces;
using Notes.Application.Notes.Queries.GetDetaildQuery;
using Notes.Domain;
using Notes.WebApi.Models;
using System;
using System.Collections.Generic;
using System.Text;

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
            var note = await _dbContext.Notes
                .Include(n => n.NoteCategories)          // ← Подгружаем связи
                    .ThenInclude(nc => nc.Category)      // ← Подгружаем категории
                .FirstOrDefaultAsync(n => n.Id == request.Id && n.UserId == request.UserId, cancellationToken);

            if (note == null)
                throw new Exception("Заметка не найдена");

            return new NoteDetailsVm
            {
                Id = note.Id,
                Title = note.Title,
                Details = note.Details,
                // ✅ Маппим категории
                Categories = note.NoteCategories
                    .Where(nc => nc.Category != null)
                    .Select(nc => new CategoryBriefVm
                    {
                        Id = nc.Category!.Id,
                        Name = nc.Category.Name
                    }).ToList()
            };
        }
    }
}
