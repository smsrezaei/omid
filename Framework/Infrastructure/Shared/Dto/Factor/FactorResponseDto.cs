using Entities.Models.ECommerce;
using Infrastructure.Shared.Dto.FactorDetail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.FactorDto;

public partial class FactorResponseDto
{
    public long Id { get; set; }

    public DateTimeOffset FactorDate { get; set; }

    public decimal Amount { get; set; }

    public decimal Discount { get; set; }

    public string FactorName { get; set; } = null!;

    public string? FactorDescription { get; set; }

    public string FactorCode { get; set; } = null!;

    public long EntityId { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    public long CreatedUser { get; set; }

    public long? DocumentId { get; set; }

    public string Status { get; set; } = null!;
    public virtual ICollection<FactorDetailResponseDto> FactorDetails { get; } = new List<FactorDetailResponseDto>();
}
