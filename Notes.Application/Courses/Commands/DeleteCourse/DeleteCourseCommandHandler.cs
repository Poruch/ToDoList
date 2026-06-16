using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Common.Exeptions;
using Notes.Application.Interafeces;
using Notes.Domain;

namespace Notes.Application.Courses.Commands.DeleteCourse
{
    public class DeleteCourseCommandHandler
        : IRequestHandler<DeleteCourseCommand>
    {
        private readonly INotesDbContext _dbContext;
        public DeleteCourseCommandHandler(INotesDbContext dbContext) =>
            _dbContext = dbContext;
        public async Task Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
        {
            Course? course = await _dbContext.Courses.FirstOrDefaultAsync(
                c => c.Id == request.Id, cancellationToken);

            if (course == null)
                throw new NotFoundException(nameof(Course), request.Id);
            if(course.UserId != request.UserId)
                throw new NotFoundException(nameof(Course), course.UserId);

            _dbContext.Courses.Remove(course);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
