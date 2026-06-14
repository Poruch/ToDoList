using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Common.Exeptions;
using Notes.Application.Interafeces;
using Notes.Domain;

namespace Notes.Application.TaskItems.Queries.GetDetailsQuery
{
    public class GetTaskItemDetailsQueryHandler
        : IRequestHandler<GetTaskItemDetailsQuery, TaskItemDetailsVm>
    {
        private readonly INotesDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetTaskItemDetailsQueryHandler(INotesDbContext dbContext,
            IMapper mapper) =>
            (_dbContext, _mapper) = (dbContext, mapper);
        public async Task<TaskItemDetailsVm> Handle(GetTaskItemDetailsQuery request,
            CancellationToken cancellationToken)
        {
            var task = await _dbContext.Tasks
                .ProjectTo<TaskItemDetailsVm>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (task == null)
                throw new NotFoundException(nameof(TaskItem), request.Id);

            return task;
        }
    }
}
