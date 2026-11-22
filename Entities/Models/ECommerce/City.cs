using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class City
{
    public decimal Id { get; set; }

    public decimal? StateId { get; set; }

    public string? Title { get; set; }

    public string? Titleen { get; set; }

    public string? Owner { get; set; }

    public string? Code { get; set; }

    public virtual ICollection<Person> People { get; set; } = new List<Person>();

    public virtual State? State { get; set; }
}
