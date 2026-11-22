using Infrastructure.Contracts.Payment.Model;

namespace SadadPaymentGateway.Model;

public class SadadTransactionResponse : TTransactionResponse 
{
    public int ResCode { get; set; }
    public string Token { get; set; }
    public string Description { get; set; }
}