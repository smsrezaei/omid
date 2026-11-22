using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.Comment.Validator;

public class CommentValidator : AbstractValidator<CommentRequestDto>
{
    public CommentValidator()
    {
        RuleFor(comment => comment.CommentText).NotEmpty().WithMessage("Please specify a comment text");
        RuleFor(comment => comment.CommentTypeId).NotEmpty().WithMessage("Please specify a commentTypeId");
        //RuleFor(comment => comment.IsActive).NotEmpty().WithMessage("Please specify an IsActive");
        RuleFor(comment => comment.EntityId).NotEmpty().WithMessage("Please specify the EntityId");
    }
}
