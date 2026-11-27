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

        public DbSet<Category> Categories { get; set; }
        public DbSet<NoteCategory> NoteCategories { get; set; }

        public DbSet<StudentCourse> StudentCourses { get; set; }
        public DbSet<StudentTask> StudentTasks { get; set; }
        public NotesDbContext(DbContextOptions<NotesDbContext> option)
            : base(option) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<NoteCategory>()
                .HasKey(nc => new { nc.NoteId, nc.CategoryId });

            modelBuilder.Entity<NoteCategory>()
                .HasOne(nc => nc.Note)
                .WithMany(n => n.NoteCategories)
                .HasForeignKey(nc => nc.NoteId);

            modelBuilder.Entity<NoteCategory>()
                .HasOne(nc => nc.Category)
                .WithMany(c => c.NoteCategories)
                .HasForeignKey(nc => nc.CategoryId);

            modelBuilder.Entity<StudentCourse>()
                .HasIndex(sc => new { sc.StudentId, sc.CourseId })
                .IsUnique();

            modelBuilder.Entity<StudentCourse>()
                .HasOne(sc => sc.Course)
                .WithMany(c => c.StudentCourses)
                .HasForeignKey(sc => sc.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // ✅ StudentTask - связь студент-задание со своим статусом
            modelBuilder.Entity<StudentTask>()
                .HasIndex(st => new { st.StudentId, st.TaskItemId })
                .IsUnique();

            modelBuilder.Entity<StudentTask>()
                .HasOne(st => st.TaskItem)
                .WithMany(t => t.StudentTasks)
                .HasForeignKey(st => st.TaskItemId)
                .OnDelete(DeleteBehavior.Cascade);
            // Индексы
            modelBuilder.Entity<Note>()
                .HasIndex(n => n.UserId);

            modelBuilder.Entity<Category>()
                .HasIndex(c => c.UserId);
            modelBuilder.ApplyConfiguration(new NoteConfiguration());
            modelBuilder.ApplyConfiguration(new TaskConfiguration());
            modelBuilder.ApplyConfiguration(new CourseConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    
    }
}
