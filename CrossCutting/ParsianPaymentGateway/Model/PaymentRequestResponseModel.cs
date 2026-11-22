using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParsianPaymentGateway.Model;

public class PaymentRequestResponseModel
{
    public short Status { get; set; }
    public long? Token { get; set; }
    public string Message { get; set; }
    public string Portal {  get; set; }
}
