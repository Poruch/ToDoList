using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Notes.Queries.GetNoteList
{
    public class GetListNotesQuery : IRequest<NoteListVm>
    {
        public Guid UserId { get; set; }
    }
}
