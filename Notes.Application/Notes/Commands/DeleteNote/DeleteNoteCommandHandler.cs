using MediatR;
using Notes.Application.Interafeces;
using Notes.Application.Common.Exeptions;
using Notes.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Notes.Commands.CreateNode
{
    public class DeleteNoteCommandHandler
        : IRequestHandler<DeleteNoteCommand>
    {
        private readonly INotesDbContext _dbContext;
        public DeleteNoteCommandHandler(INotesDbContext dbContext) =>
            _dbContext = dbContext;
        public async Task Handle(DeleteNoteCommand request, CancellationToken cancellationToken)
        {
            var note = await _dbContext.Notes
                 .FindAsync(new object[] {request.Id});
            if (note == null || note.UserId != request.UserId)
                throw new NotFoundException(nameof(Note), request.Id);
            _dbContext.Notes.Remove(note);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
