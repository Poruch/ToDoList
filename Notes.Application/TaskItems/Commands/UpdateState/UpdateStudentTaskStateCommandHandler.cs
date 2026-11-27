using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;
using Notes.Domain;

namespace Notes.Application.StudentTasks.Commands.UpdateStudentTaskState
{
    public class UpdateStudentTaskStateCommandHandler : IRequestHandler<UpdateStudentTaskStateCommand>
    {
        private readonly INotesDbContext _context;

        public UpdateStudentTaskStateCommandHandler(INotesDbContext context)
        {
            _context = context;
        }

        public async Task Handle(UpdateStudentTaskStateCommand request, CancellationToken cancellationToken)
        {
            // Проверяем, что задание существует и студент имеет доступ к курсу
            var task = await _context.Tasks
                .Include(t => t.Course)
                    .ThenInclude(c => c.StudentCourses)
                .FirstOrDefaultAsync(t => t.Id == request.TaskItemId, cancellationToken);

            if (task == null)
                throw new Exception("Задание не найдено");

            var hasAccess = task.Course!.StudentCourses.Any(sc => sc.StudentId == request.StudentId);
            if (!hasAccess)
                throw new UnauthorizedAccessException("У вас нет доступа к этому заданию");

            // Ищем или создаём запись StudentTask
            var studentTask = await _context.StudentTasks
                .FirstOrDefaultAsync(st => st.StudentId == request.StudentId && st.TaskItemId == request.TaskItemId, cancellationToken);

            if (studentTask == null)
            {
                studentTask = new StudentTask
                {
                    Id = Guid.NewGuid(),
                    StudentId = request.StudentId,
                    TaskItemId = request.TaskItemId,
                    State = request.State,
                    CompletedAt = request.State == TaskState.Completed ? DateTime.UtcNow : null
                };
                _context.StudentTasks.Add(studentTask);
            }
            else
            {
                studentTask.State = request.State;
                studentTask.CompletedAt = request.State == TaskState.Completed ? DateTime.UtcNow : null;
            }

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}