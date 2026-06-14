using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Common.Exeptions;
using Notes.Application.Interafeces;
using Notes.Domain;

namespace Notes.Application.Courses.Queries.GetDetailsQuery
{
    public class GetCourseDetailsQueryHandler
        : IRequestHandler<GetCourseDetailsQuery, CourseDetailsVm>
    {
        private readonly INotesDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetCourseDetailsQueryHandler(INotesDbContext dbContext,
            IMapper mapper) =>
            (_dbContext, _mapper) = (dbContext, mapper);
        public async Task<CourseDetailsVm> Handle(GetCourseDetailsQuery request,
            CancellationToken cancellationToken)
        {
            var course = await _dbContext.Courses
                .ProjectTo<CourseDetailsVm>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

            if (course == null)
                throw new NotFoundException(nameof(Course), request.Id);

            return course;
        }
    }
}
