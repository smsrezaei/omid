using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParsianPaymentGateway.Model;

public class PaymentRequestModel 
{
    public string LoginAccount { get; set; }
    public long UserId { get; set; }
    public long OrderId { get; set; }
    public long Amount { get; set; }
    public string CallBackUrl { get; set; }
    public string? AdditionalData { get; set; }
    public string? Originator { get; set; }
    public string? IBAN { get; set; }
    //public string? RedirectSuccessUrl { get; set; }
    //public string? RedirectErrorUrl { get; set; }
    //public string Password { get; set; }
}