using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class RoleClaim
{
    public int Id { get; set; }

    public long RoleId { get; set; }

    public string ClaimType { get; set; } = null!;

    public string ClaimValue { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;
}
