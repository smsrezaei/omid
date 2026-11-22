using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class PersonType
{
    public long Id { get; set; }

    public string PersonTypeName { get; set; } = null!;

    public virtual ICollection<Person> People { get; set; } = new List<Person>();
}
