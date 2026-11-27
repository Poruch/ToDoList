using Microsoft.EntityFrameworkCore;
using Notes.Domain;

namespace Notes.Application.Interafeces
{
    public interface INotesDbContext
    {
        DbSet<Note> Notes { get; set;  }
        DbSet<Course> Courses { get; set;  }
        DbSet<TaskItem> Tasks { get; set;  }
        public DbSet<Category> Categories { get; set; }
        public DbSet<NoteCategory> NoteCategories { get; set; }
        DbSet<StudentCourse> StudentCourses { get; set; }
        DbSet<StudentTask> StudentTasks { get; set; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}

