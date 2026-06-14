using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Common.Exeptions;
using Notes.Application.Interafeces;
using Notes.Domain;

namespace Notes.Application.TaskItems.Commands.UpdateTaskItem
{
    public class UpdateTaskItemCommandHandler
        : IRequestHandler<UpdateTaskItemCommand>
    {
        private readonly INotesDbContext _dbContext;
        public UpdateTaskItemCommandHandler(INotesDbContext dbContext) =>
            _dbContext = dbContext;
        public async Task Handle(UpdateTaskItemCommand request, CancellationToken cancellationToken)
        {
            TaskItem? oldTask = await _dbContext.Tasks.FirstOrDefaultAsync(
                t => t.Id == request.Id, cancellationToken);

            if (oldTask == null)
                throw new NotFoundException(nameof(TaskItem), request.Id);

            oldTask.Title = request.Title ?? oldTask.Title;
            oldTask.Description = request.Description ?? oldTask.Description;
            oldTask.Deadline = request.Deadline ?? oldTask.Deadline;
            oldTask.CourseId = request.CourseId != Guid.Empty ? request.CourseId : oldTask.CourseId;

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
