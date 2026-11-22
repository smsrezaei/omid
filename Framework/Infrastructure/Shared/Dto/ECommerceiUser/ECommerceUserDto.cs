
using Infrastructure.Shared.Dto.Person;
using Infrastructure.Shared.Dto.UserRole;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.ECommerce;

public class ECommerceUserDto
{
    public long Id { get; set; }
    public string TinaUserId { get; set; } = null!;
    public bool IsActive { get; set; }
    public string? Password { get; set; }
    public PersonRequestDto Person { get; set; }
    public List<UserRoleDto> UserRoles { get; set; }
}
