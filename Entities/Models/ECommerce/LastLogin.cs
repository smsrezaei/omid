using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class LastLogin
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public DateTimeOffset LastLoginTime { get; set; }
}
