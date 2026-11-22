using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.Common;

public class StateDto
{
    public decimal Id { get; set; }

    public string? Title { get; set; }

    public string? Code { get; set; }

    public string? Title2 { get; set; }

    public string? Nationalcode { get; set; }

    public decimal? CountryId { get; set; }

    public string? Telcode { get; set; }
}
