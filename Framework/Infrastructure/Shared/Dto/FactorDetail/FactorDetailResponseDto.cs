using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.FactorDetail;

public class FactorDetailResponseDto
{
    public long Id { get; set; }

    public long ProductId { get; set; }

    public decimal Price { get; set; }

    public string? Description { get; set; }

    public long FactorId { get; set; }

    public long Count { get; set; }
}
