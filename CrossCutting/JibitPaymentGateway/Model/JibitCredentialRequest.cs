using Infrastructure.Contracts.Payment.Model;

namespace JibitPaymentGateway.Model;

public class JibitCredentialRequest : TCredentialRequest
{
    public string JibitKey { get; set; }
    public string JibitPassword { get; set; }
}