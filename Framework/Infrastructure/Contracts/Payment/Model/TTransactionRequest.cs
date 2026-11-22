namespace Infrastructure.Contracts.Payment.Model;

public class TTransactionRequest
{
    public decimal Amount { get; set; }
    public string CallbackUrl { get; set; }
    public string ClientReferenceNumber { get; set; }
    public string MobileNumber { get; set; }
    public string Description { get; set; }
}