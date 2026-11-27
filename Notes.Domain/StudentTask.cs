namespace Notes.Domain
{
    public class StudentTask
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public Guid TaskItemId { get; set; }
        public TaskItem? TaskItem { get; set; }
        public TaskState State { get; set; } = TaskState.Not_start;
        public DateTime? CompletedAt { get; set; }
    }
}