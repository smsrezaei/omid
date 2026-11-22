using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class FileEntityType
{
    public long Id { get; set; }

    public string FileEntityTypeName { get; set; } = null!;

    public virtual ICollection<File> Files { get; set; } = new List<File>();
}
