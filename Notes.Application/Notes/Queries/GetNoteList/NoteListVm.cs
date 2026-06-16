namespace Notes.WebApi.Models
{
    public class NoteListVm
    {
        public List<NoteListItemVm> Notes { get; set; } = new();
    }

    public class NoteListItemVm
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = "";
        public string? Content { get; set; }
        public string? Details { get; set; }

        // ✅ ДОБАВЛЕНО: список категорий
        public List<CategoryBriefVm> Categories { get; set; } = new();
    }

    // ✅ Новый класс для краткой информации о категории
    public class CategoryBriefVm
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
    }
}