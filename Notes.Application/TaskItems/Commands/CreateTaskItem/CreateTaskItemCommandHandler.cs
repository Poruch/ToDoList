using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;
using Notes.Domain;

namespace Notes.Application.Tasks.Commands.CreateTask
{
    public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, Guid>
    {
        private readonly INotesDbContext _context;

        public CreateTaskCommandHandler(INotesDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
        {
            // Проверяем, что курс существует и принадлежит админу
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == request.CourseId && c.OwnerId == request.OwnerId, cancellationToken);

            if (course == null)
                throw new UnauthorizedAccessException("Курс не найден или у вас нет прав");

            var task = new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                Deadline = request.Deadline,
                CourseId = request.CourseId
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync(cancellationToken);
            return task.Id;
        }
    }
}