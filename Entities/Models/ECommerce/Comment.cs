using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class Comment
{
    public long Id { get; set; }

    public long CommentTypeId { get; set; }

    public string CommentText { get; set; } = null!;

    public long EntityId { get; set; }

    public long CreatedUser { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    public bool IsActive { get; set; }

    public long? ParentId { get; set; }

    public string? CreatedUserName { get; set; }

    public long? TagId { get; set; }

    public virtual CommentType CommentType { get; set; } = null!;
}
