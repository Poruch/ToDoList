using FluentValidation;
using Notes.Application.Notes.Commands.CreateNode;
using Notes.Application.Notes.Queries.GetDetaildQuery;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Notes.Commands.CreateNote
{
    internal class GetNoteDetailsQueryValidation : AbstractValidator<GetNoteDetailsQuery>
    {
        GetNoteDetailsQueryValidation()
        {
            RuleFor(updateNoteCommand => updateNoteCommand.UserId).NotEqual(Guid.Empty);
            RuleFor(updateNoteCommand => updateNoteCommand.Id).NotEqual(Guid.Empty);
        }

    }
}
