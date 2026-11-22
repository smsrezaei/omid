namespace Infrastructure.Contracts.Payment.Model;

public class TomanVerifyResponse : TVerifyResponse
{
    public Guid Uuid { get; set; }
    public int Amount { get; set; }
    public string MobileNumber { get; set; }
    public string TrackerId { get; set; }
    public string Psp { get; set; }
    public string Terminal { get; set; }
    public string TraceNumber { get; set; }
    public string ReferenceNumber { get; set; }
    public string DigitalReceiptNumber { get; set; }
    public int Status { get; set; }
    public string? ErrorDetail { get; set; }
    public string MaskedPaidCardNumber { get; set; }
    public long ReverseTraceNumber { get; set; }
    public long ReverseReferenceNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime VerifiedAt { get; set; }
    public DateTime? ReversedAt { get; set; }
}