using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class MessageType
{
    public long Id { get; set; }

    public string MessageTypeName { get; set; } = null!;

    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
}
