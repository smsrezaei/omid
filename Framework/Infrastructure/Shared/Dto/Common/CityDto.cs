using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.Common;

public class CityDto
{
    public decimal Id { get; set; }

    public decimal? StateId { get; set; }

    public string? Title { get; set; }

    public string? Titleen { get; set; }

    public string? Owner { get; set; }

    public string? Code { get; set; }
}
