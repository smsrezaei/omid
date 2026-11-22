using Infrastructure.Contracts.Payment.Model;

namespace JibitPaymentGateway.Model;

public class JibitVerifyRequest : TVerifyRequest
{
    public string AccountNumber { get; set; }
    public string ReferenceNumber { get; set; }
}