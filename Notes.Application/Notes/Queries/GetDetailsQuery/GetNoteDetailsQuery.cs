using MediatR;
using Notes.Application.Notes.Queries.GetDetailsQuery;
using Notes.WebApi.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Notes.Queries.GetDetaildQuery
{
    public class GetNoteDetailsQuery : IRequest<NoteDetailsVm>
    {
        public Guid UserId { get; set; }
        public Guid Id { get; set; }

    }
}
