using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;

namespace Notes.Application.Tasks.Commands.UpdateTask
{
    public class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand>
    {
        private readonly INotesDbContext _context;

        public UpdateTaskCommandHandler(INotesDbContext context)
        {
            _context = context;
        }

        public async Task Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
        {
            var task = await _context.Tasks
                .Include(t => t.Course)
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (task == null || task.Course!.OwnerId != request.OwnerId)
                throw new UnauthorizedAccessException("Задание не найдено или у вас нет прав");

            task.Title = request.Title;
            task.Description = request.Description;
            task.Deadline = request.Deadline;

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}