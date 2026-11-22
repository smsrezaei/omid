using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class Product : BaseEntity
{
    //public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public long? Picture { get; set; }

    public long? ShortVideo { get; set; }

    public bool IsActive { get; set; }

    public long Count { get; set; }
}
