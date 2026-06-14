using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;

namespace Notes.Application.TaskItems.Queries.GetTaskItemList
{
    public class GetListTaskItemsQueryHandler
        : IRequestHandler<GetListTaskItemsQuery, TaskItemListVm>
    {

        private readonly INotesDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetListTaskItemsQueryHandler(INotesDbContext dbContext,
            IMapper mapper) =>
            (_dbContext, _mapper) = (dbContext, mapper);
        public async Task<TaskItemListVm> Handle(GetListTaskItemsQuery request,
            CancellationToken cancellationToken)
        {
            var tasks = await _dbContext.Tasks.Where(t => t.CourseId == request.CourseId)
                .ProjectTo<TaskItemLookupDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return new TaskItemListVm() { Tasks = tasks };
        }
    }
}
