using FluentValidation;
using Notes.Application.Notes.Commands.CreateNode;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Notes.Commands.CreateNote
{
    internal class DeleteNoteCommandValidation : AbstractValidator<DeleteNoteCommand>
    {
        DeleteNoteCommandValidation()
        {
            RuleFor(deleteNoteCommand => deleteNoteCommand.UserId).NotEqual(Guid.Empty);
            RuleFor(deleteNoteCommand => deleteNoteCommand.Id).NotEqual(Guid.Empty);
        }

    }
}
