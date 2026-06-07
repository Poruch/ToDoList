using System;
using System.Collections.Generic;
using System.Text;
using Notes.Domain;
using Microsoft.EntityFrameworkCore;

namespace Notes.Application.Interafeces
{
    public interface INotesDbContext
    {
        DbSet<Note> Notes { get; set;  }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
