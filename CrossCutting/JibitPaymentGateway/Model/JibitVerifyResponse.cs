using Infrastructure.Contracts.Payment.Model;

namespace JibitPaymentGateway.Model;

public class JibitVerifyResponse : TVerifyResponse
{
    public string MerchantVerificationStatus { get; set; }
}