using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Common.Exeptions;
using Notes.Application.Interafeces;
using Notes.Domain;

namespace Notes.Application.TaskItems.Commands.DeleteTaskItem
{
    public class DeleteTaskItemCommandHandler
        : IRequestHandler<DeleteTaskItemCommand>
    {
        private readonly INotesDbContext _dbContext;
        public DeleteTaskItemCommandHandler(INotesDbContext dbContext) =>
            _dbContext = dbContext;
        public async Task Handle(DeleteTaskItemCommand request, CancellationToken cancellationToken)
        {
            TaskItem? task = await _dbContext.Tasks.FirstOrDefaultAsync(
                t => t.Id == request.Id, cancellationToken);

            if (task == null)
                throw new NotFoundException(nameof(TaskItem), request.Id);

            _dbContext.Tasks.Remove(task);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
