using MediatR;

namespace Notes.Application.Categories.Queries.GetCategories
{
    public class GetCategoriesQuery : IRequest<List<CategoryVm>>
    {
        public Guid UserId { get; set; }
    }

    public class CategoryVm
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public int NotesCount { get; set; }
    }
}