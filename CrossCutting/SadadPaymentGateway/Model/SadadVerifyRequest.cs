using Infrastructure.Contracts.Payment.Model;

namespace SadadPaymentGateway.Model;

public class SadadVerifyRequest : TVerifyRequest
{
    public string Token { get; set; }
    public string SignData { get; set; }
}