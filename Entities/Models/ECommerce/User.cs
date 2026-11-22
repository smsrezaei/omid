using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class User
{
    public long Id { get; set; }

    public string TinaUserId { get; set; } = null!;

    public bool IsActive { get; set; }
    public virtual Person? Person { get; set; }
    public virtual ICollection<UserRole> UserRoles { get; } = new List<UserRole>();
}
