using Infrastructure.Contracts.Payment.Model;

namespace SadadPaymentGateway.Model;

public class SadadVerifyResponse : TVerifyResponse
{
    public int ResCode { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
    public string RetrivalRefNo { get; set; }
    public string SystemTraceNo { get; set; }
    public long OrderId { get; set; }
    public string TransactionDate { get; set; }
    public string CardHolderFullName { get; set; }
}