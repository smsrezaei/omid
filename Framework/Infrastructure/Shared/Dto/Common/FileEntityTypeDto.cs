using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.Common;

public class FileEntityTypeDto
{
    public long Id { get; set; }

    public string FileEntityTypeName { get; set; } = null!;
}
