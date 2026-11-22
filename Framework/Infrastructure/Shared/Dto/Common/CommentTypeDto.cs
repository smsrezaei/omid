using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.Common;

public class CommentTypeDto
{
    public long Id { get; set; }

    public string CommentTypeName { get; set; } = null!;
}
