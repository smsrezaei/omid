using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class File
{
    public long Id { get; set; }

    public string FileName { get; set; } = null!;

    public string FileType { get; set; } = null!;

    public string FileContent { get; set; } = null!;

    public DateTimeOffset CreatedDate { get; set; }

    public long CreatedUser { get; set; }

    public DateTimeOffset? DeletedDate { get; set; }

    public long? DeletedUser { get; set; }

    public decimal FileSize { get; set; }

    public string FileExtension { get; set; } = null!;

    public string? FileUrl { get; set; }

    public long? FileEntityTypeId { get; set; }

    public long? EntityId { get; set; }

    public virtual FileEntityType? FileEntityType { get; set; }
}
