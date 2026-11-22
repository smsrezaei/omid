using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class Factor : BaseEntity
{
    //public long Id { get; set; }

    public DateTimeOffset FactorDate { get; set; }

    public decimal Amount { get; set; }

    public decimal Discount { get; set; }

    public string FactorName { get; set; } = null!;

    public string? FactorDescription { get; set; }

    public string FactorCode { get; set; } = null!;

    public long EntityId { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    public long CreatedUser { get; set; }

    public long? DocumentId { get; set; }

    public string Status { get; set; } = null!;
    public virtual ICollection<FactorDetail> FactorDetails { get; set; } = new List<FactorDetail>();

}
