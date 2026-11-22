using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.Message.Validator;

public class MessageValidator:AbstractValidator<MessageRequestDto>
{
    public MessageValidator()
    {
        RuleFor(Message => Message.FullName).NotEmpty().WithMessage("Please specify the FullName");
        RuleFor(Message => Message.MessageText).NotEmpty().WithMessage("Please specify the MessageText");
        RuleFor(Message => Message.MessageTypeId).NotEmpty().WithMessage("Please specify the MessageTypeId");
        //RuleFor(Message => Message.IsRead).NotEmpty().WithMessage("Please specify the IsRead");
    }
}
