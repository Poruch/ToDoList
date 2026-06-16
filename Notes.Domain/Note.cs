namespace Notes.Domain
{
    public class Note
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Title { get; set; }
        public string Details { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? EditTime { get; set; }

        public List<NoteCategory> NoteCategories { get; set; } = new();
    }
}
