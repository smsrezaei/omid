using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.Common;

public class MessageTypeDto
{
    public long Id { get; set; }

    public string MessageTypeName { get; set; } = null!;
}
