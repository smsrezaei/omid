using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.Product;

public class ProductResponseDto
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public long? Picture { get; set; }

    public long? ShortVideo { get; set; }

    public bool IsActive { get; set; }

    public long Count { get; set; }
}
