using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;

namespace Notes.Application.Courses.Queries.GetCourseList
{
    public class GetListCoursesQueryHandler
        : IRequestHandler<GetListCoursesQuery, CourseListVm>
    {

        private readonly INotesDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetListCoursesQueryHandler(INotesDbContext dbContext,
            IMapper mapper) =>
            (_dbContext, _mapper) = (dbContext, mapper);
        public async Task<CourseListVm> Handle(GetListCoursesQuery request,
            CancellationToken cancellationToken)
        {
            var courses = await _dbContext.Courses
                .ProjectTo<CourseLookupDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return new CourseListVm() { Courses = courses };
        }
    }
}
