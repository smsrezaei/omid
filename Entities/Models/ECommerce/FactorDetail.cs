using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class FactorDetail : BaseEntity
{
    //public long Id { get; set; }

    public long ProductId { get; set; }

    public decimal Price { get; set; }

    public string? Description { get; set; }

    public long FactorId { get; set; }

    public long Count { get; set; }
    public virtual Product Product { get; set; } = null!;
}
