using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.UserRole.Validator;

public class UserRoleValidator:AbstractValidator<UserRoleDto>
{
    public UserRoleValidator()
    {
        RuleFor(UserRole => UserRole.UserId).NotEmpty().WithMessage("Please specify the UserId");
        RuleFor(UserRole => UserRole.RoleId).NotEmpty().WithMessage("Please specify the RoleId");
    }
}
