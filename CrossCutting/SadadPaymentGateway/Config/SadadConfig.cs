namespace SadadPaymentGateway.Config;

public class SadadConfig
{
    public string SadadPaymentApiUrl { get; set; }
    public string SadadVerifyApiUrl { get; set; }
    public string SadadRedirectUrl { get; set; }
    public string SadadTerminalKey { get; set; }
    public long SadadTerminalId { get; set; }
    public string SadadMerchantId { get; set; }
    public string SadadCallbackUrl { get; set; }
}
