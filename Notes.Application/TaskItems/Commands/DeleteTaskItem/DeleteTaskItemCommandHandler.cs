using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;

namespace Notes.Application.Tasks.Commands.DeleteTask
{
    public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand>
    {
        private readonly INotesDbContext _context;

        public DeleteTaskCommandHandler(INotesDbContext context)
        {
            _context = context;
        }

        public async Task Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
        {
            var task = await _context.Tasks
                .Include(t => t.Course)
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (task == null || task.Course!.OwnerId != request.OwnerId)
                throw new UnauthorizedAccessException("Задание не найдено или у вас нет прав");

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}