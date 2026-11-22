using ParsianPaymentGateway.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParsianPaymentGateway.Contract;

public interface IParsianPaymentGateway
{
    public Task<PaymentRequestResponseModel> PaymentRequest(PaymentRequestModel model);
    public Task<PaymentConfirmResponseModel> ConfirmPayment(string loginAccount, string token);
}
