using System.ComponentModel.DataAnnotations;

namespace ParsianPaymentGateway.Model;

public class PaymentComfirmRequestModel
{
    public long? Token { get; set; }

    public long OrderId { get; set; }

    public int? TerminalNo { get; set; }

    public long? RRN { get; set; }

    public short? status { get; set; }
}
