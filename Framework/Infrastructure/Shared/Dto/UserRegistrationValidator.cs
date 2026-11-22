using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto;

public class UserRegistrationValidator: AbstractValidator<UserRegistrationDto>
{
    public UserRegistrationValidator()
    {
        RuleFor(UserRegistration => UserRegistration.UserName).NotEmpty().WithMessage("Please specify the UserName");
        //RuleFor(UserRegistration => UserRegistration.Password).NotEmpty().WithMessage("Please specify the Password");
    }
}
