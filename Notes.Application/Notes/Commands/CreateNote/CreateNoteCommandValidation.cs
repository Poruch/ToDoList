using FluentValidation;
using Notes.Application.Notes.Commands.CreateNode;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Notes.Commands.CreateNote
{
    internal class CreateNoteCommandValidation : AbstractValidator<CreateNoteCommand>
    {
        CreateNoteCommandValidation()
        {
            RuleFor(createNoteCommand => createNoteCommand.UserId).NotEqual(Guid.Empty);
            RuleFor(createNoteCommand => createNoteCommand.Title).NotEmpty().MaximumLength(250);
        }

    }
}
