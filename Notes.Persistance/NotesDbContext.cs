using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;
using Notes.Domain;
using Notes.Persistance.EntityTypesConfigurstions;

namespace Notes.Persistance
{
    public class NotesDbContext : DbContext, INotesDbContext
    {
        public DbSet<Note> Notes { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
           public NotesDbContext(DbContextOptions<NotesDbContext> option)
            : base(option) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new NoteConfiguration());
            modelBuilder.ApplyConfiguration(new TaskConfiguration());
            modelBuilder.ApplyConfiguration(new CourseConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    
    }
}
