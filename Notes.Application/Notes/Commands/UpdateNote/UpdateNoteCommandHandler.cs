using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;
using Notes.Domain;
using Notes.Application.Common.Exeptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Notes.Commands.CreateNode
{
    public class UpdateNoteCommandHandler
        : IRequestHandler<UpdateNoteCommand>
    {
        private readonly INotesDbContext _dbContext;
        public UpdateNoteCommandHandler(INotesDbContext dbContext) =>
            _dbContext = dbContext;
        public async Task Handle(UpdateNoteCommand request, CancellationToken cancellationToken)
        {
            Note? oldNote = await _dbContext.Notes.FirstOrDefaultAsync(
                note => note.Id == request.Id,cancellationToken);

            if (oldNote == null || oldNote.UserId != request.UserId)
                throw new NotFoundException(nameof(Note), request.Id);

            oldNote.Details = request.Details ?? oldNote.Details;
            oldNote.Title = request.Title ?? oldNote.Title;
            oldNote.EditTime = DateTime.Now;

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
