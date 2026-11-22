using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class Message
{
    public long Id { get; set; }

    public string FullName { get; set; } = null!;

    public string? Email { get; set; }

    public string? MobileNumber { get; set; }

    public string? Subject { get; set; }

    public string MessageText { get; set; } = null!;

    public long MessageTypeId { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    public bool IsRead { get; set; }

    public int Status { get; set; }

    public virtual MessageType MessageType { get; set; } = null!;
}
