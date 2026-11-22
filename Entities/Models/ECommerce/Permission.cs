using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class Permission
{
    public long Id { get; set; }

    public string Controller { get; set; } = null!;

    public string Action { get; set; } = null!;

    public string Roles { get; set; } = null!;
}
