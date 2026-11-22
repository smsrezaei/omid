using Entities.Models.ECommerce;

namespace Infrastructure.Shared.Dto.FactorDto;

public partial class FactorRequestDto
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

}
