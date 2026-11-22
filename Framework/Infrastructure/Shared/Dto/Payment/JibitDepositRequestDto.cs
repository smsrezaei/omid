namespace Infrastructure.Shared.Dto.Payment;

public class JibitDepositRequestDto
{
    public long Id { get; set; }
    public string CardNumber { get; set; }
    public decimal Amount { get; set; }
    public string CallbackUrl { get; set; }
    public string ClientReferenceNumber { get; set; }
    public string MobileNumber { get; set; }
    public string Description { get; set; }
}
