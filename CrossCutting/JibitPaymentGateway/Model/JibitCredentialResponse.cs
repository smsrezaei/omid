using Infrastructure.Contracts.Payment.Model;

namespace JibitPaymentGateway.Model;

public class JibitCredentialResponse : TCredentialResponse
{
    public string Token { get; set; }
}