using System.ComponentModel.DataAnnotations;

namespace Notes.Domain
{
    public class Category
    {
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = "";

        public string? Description { get; set; }
        public Guid UserId { get; set; }

        // Навигационное свойство
        public List<NoteCategory> NoteCategories { get; set; } = new();
    }
}