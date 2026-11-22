using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class CommentType
{
    public long Id { get; set; }

    public string CommentTypeName { get; set; } = null!;

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
