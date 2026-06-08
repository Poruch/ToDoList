using FluentValidation;
using Notes.Application.Notes.Commands.CreateNode;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Notes.Commands.CreateNote
{
    internal class UpdateNoteCommandValidation : AbstractValidator<UpdateNoteCommand>
    {
        UpdateNoteCommandValidation()
        {
            RuleFor(updateNoteCommand => updateNoteCommand.UserId).NotEqual(Guid.Empty);
            RuleFor(updateNoteCommand => updateNoteCommand.Id).NotEqual(Guid.Empty);
            RuleFor(updateNoteCommand => updateNoteCommand.Title).NotEmpty().MaximumLength(250);
        }

    }
}
