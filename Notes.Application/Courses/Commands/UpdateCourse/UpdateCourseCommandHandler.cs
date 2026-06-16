using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Common.Exeptions;
using Notes.Application.Interafeces;
using Notes.Domain;

namespace Notes.Application.Courses.Commands.UpdateCourse
{
    public class UpdateCourseCommandHandler
        : IRequestHandler<UpdateCourseCommand>
    {
        private readonly INotesDbContext _dbContext;
        public UpdateCourseCommandHandler(INotesDbContext dbContext) =>
            _dbContext = dbContext;
        public async Task Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
        {
            Course? oldCourse = await _dbContext.Courses.FirstOrDefaultAsync(
                course => course.Id == request.Id, cancellationToken);

            if (oldCourse == null)
                throw new NotFoundException(nameof(Course), request.Id);
            if(oldCourse.UserId == request.UserId)
                throw new NotFoundException(nameof(Course), request.UserId);

            oldCourse.Name = request.Name ?? oldCourse.Name;
            oldCourse.Description = request.Description ?? oldCourse.Description;
            oldCourse.ProfessorName = request.ProfessorName ?? oldCourse.ProfessorName;

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
