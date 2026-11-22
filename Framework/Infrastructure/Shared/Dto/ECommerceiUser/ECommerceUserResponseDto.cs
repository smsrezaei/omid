using Infrastructure.Shared.Dto.Person;
using Infrastructure.Shared.Dto.UserRole;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.ECommerce;

public class ECommerceUserResponseDto
{
    public long Id { get; set; }
    public string TinaUserId { get; set; } = null!;
    public bool IsActive { get; set; }
    public PersonResponseDto Person { get; set; }
    public List<UserRoleDto> Roles { get; set; }
}
