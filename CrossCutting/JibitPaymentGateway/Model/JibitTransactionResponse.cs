using Infrastructure.Contracts.Payment.Model;

namespace JibitPaymentGateway.Model;

public class JibitTransactionResponse : TTransactionResponse
{
    public string PurchaseId { get; set; }
    public string PspSwitchingUrlTransactionId { get; set; }
}