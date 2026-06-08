using FluentValidation;
using Notes.Application.Notes.Commands.CreateNode;
using Notes.Application.Notes.Queries.GetNoteList;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Notes.Commands.CreateNote
{
    internal class GetListNotesQueryValidation : AbstractValidator<GetListNotesQuery>
    {
        GetListNotesQueryValidation()
        {
            RuleFor(updateNoteCommand => updateNoteCommand.UserId).NotEqual(Guid.Empty);
        }

    }
}
