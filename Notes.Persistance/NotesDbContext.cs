using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Notes.Application.Interafeces;
using Microsoft.EntityFrameworkCore;
using Notes.Domain;
using Notes.Persistance.EntityTypesConfigurstions;

namespace Notes.Persistance
{
    public class NotesDbContext : DbContext, INotesDbContext
    {
        public DbSet<Note> Notes { get; set; }
           public NotesDbContext(DbContextOptions<NotesDbContext> option)
            : base(option) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new NoteConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    
    }
}
