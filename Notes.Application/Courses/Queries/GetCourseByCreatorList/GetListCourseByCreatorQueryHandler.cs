using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;

namespace Notes.Application.Courses.Queries.GetCourseList
{
    public class GetListCourseByCreatorQueryHandler
        : IRequestHandler<GetListCourseByCreatorQuery, CourseByCreatorListVm>
    {

        private readonly INotesDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetListCourseByCreatorQueryHandler(INotesDbContext dbContext,
            IMapper mapper) =>
            (_dbContext, _mapper) = (dbContext, mapper);
        public async Task<CourseByCreatorListVm> Handle(GetListCourseByCreatorQuery request,
            CancellationToken cancellationToken)
        {
            var courses = await _dbContext.Courses.Where(course => course.OwnerId == request.UserId)
                .ProjectTo<CourseByCreatorLookupDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return new CourseByCreatorListVm() { Courses = courses };
        }
    }
}
