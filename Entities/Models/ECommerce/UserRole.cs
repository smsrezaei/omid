using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class UserRole
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public long RoleId { get; set; }
    public virtual User User { get; set; } = null!;
    public virtual Role Role { get; set; } = null!;
}
