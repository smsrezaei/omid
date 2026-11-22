using Infrastructure.Contracts.Payment.Model;

namespace SadadPaymentGateway.Model;

public class SadadTransactionRequest : TTransactionRequest
{
    public string MerchantId { get; set; }
    public long TerminalId { get; set; }
    public string TerminalKey { get; set; }
    public long OrderId { get; set; }
    public DateTime LocalDateTime { get; set; }
    public string SignData { get; set; }
    public string ReturnUrl { get; set; }
    public string AdditionalData { get; set; }
}