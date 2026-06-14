using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Common.Exeptions;
using Notes.Application.Interafeces;
using Notes.Domain;

namespace Notes.Application.TaskItems.Commands.CreateTaskItem
{
    public class CreateTaskItemCommandHandler
        : IRequestHandler<CreateTaskItemCommand, Guid>
    {
        private readonly INotesDbContext _dbContext;
        public CreateTaskItemCommandHandler(INotesDbContext dbContext) =>
            _dbContext = dbContext;
        public async Task<Guid> Handle(CreateTaskItemCommand request,
            CancellationToken cancellationToken)
        {
            var courseExists = await _dbContext.Tasks.AnyAsync(
                c => c.Id == request.CourseId, cancellationToken);

            if (!courseExists)
                throw new NotFoundException(nameof(Course), request.CourseId);

            var taskItem = new TaskItem()
            {
                Title = request.Title,
                Description = request.Description,
                Deadline = request.Deadline,
                CourseId = request.CourseId,
                Id = Guid.NewGuid(),
            };

            await _dbContext.Tasks.AddAsync(taskItem, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return taskItem.Id;
        }
    }
}
