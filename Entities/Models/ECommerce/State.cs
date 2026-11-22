using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class State
{
    public decimal Id { get; set; }

    public string? Title { get; set; }

    public string? Code { get; set; }

    public string? Title2 { get; set; }

    public string? Nationalcode { get; set; }

    public decimal? CountryId { get; set; }

    public string? Telcode { get; set; }

    public virtual ICollection<City> Cities { get; set; } = new List<City>();
}
