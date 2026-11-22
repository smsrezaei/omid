using System.Net.Security;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Options;
using MellatPaymentGateway.Config;
using Infrastructure.Contracts.Payment.Mellat;

namespace MellatPaymentGateway
{

    public class MellatPaymentGateway : IMellatPaymentGateway
    {
        private readonly IOptions<MellatServiceConfig> _options;
        public MellatPaymentGateway(IOptions<MellatServiceConfig> options)
        {
            this._options = options;
        }

        public async Task<string> TransactionRequest(string userName, long mobileNo, decimal amount, long orderId, string additionalData )
        {
            string postRefId = "";

            if (userName == null)
                throw new Exception("Username must be filled");
            //db.InsertPayment(_name, _email, _amount, "پرداخت نشده", ref payment_id);
            try
            {
                BypassCertificateError();
                BankMellat.PaymentGatewayClient bp = new BankMellat.PaymentGatewayClient( 
                    BankMellat.PaymentGatewayClient.EndpointConfiguration.PaymentGatewayImplPort , _options.Value.PgwSite);
                BankMellat.bpPayRequestResponse result = await bp.bpPayRequestAsync(
                    new BankMellat.bpPayRequest
                    {
                        Body = new BankMellat.bpPayRequestBody
                        {
                            terminalId = _options.Value.TerminalId,
                            userName = _options.Value.UserName,
                            userPassword = _options.Value.UserPassword,
                            payerId = _options.Value.PayerId.ToString(),
                            amount = (long)amount,
                            localDate = SetDefaultDate(),
                            localTime = SetDefaultTime(),
                            callBackUrl = _options.Value.CallBackUrl+"?userName="+ userName+ "&orderId=" + orderId,
                            additionalData = additionalData,
                            orderId = orderId,
                            mobileNo = "98"+mobileNo.ToString(),
                             
                        }
                    });
                string[] res = result.Body.@return.Split(',');
                if (res[0] == "0")
                {
                    Console.WriteLine("پرداخت نشده", res[1], "");
                    postRefId = res[1];
                }
                else
                {
                    throw new Exception("خطای " + res[0] + " در ارتباط با بانک");
                }
            }
            catch
            {
                throw new Exception("خطا در ارتباط با درگاه بانک ملت");
            }
            return postRefId;
        }

        public async Task<bool> TransactionVerify(long SaleOrderId, string SaleRefrenceId)
        {
            try
            {
                BypassCertificateError();
                BankMellat.PaymentGatewayClient bp = new BankMellat.PaymentGatewayClient(
                    BankMellat.PaymentGatewayClient.EndpointConfiguration.PaymentGatewayImplPort, _options.Value.PgwSite);
                BankMellat.bpVerifyRequestResponse result = await bp.bpVerifyRequestAsync(new BankMellat.bpVerifyRequest
                {
                    Body = new BankMellat.bpVerifyRequestBody
                    { 
                        orderId = SaleOrderId, 
                        saleOrderId = SaleOrderId, 
                        saleReferenceId = long.Parse(SaleRefrenceId), 
                        terminalId = _options.Value.TerminalId , 
                        userName = _options.Value.UserName, 
                        userPassword = _options.Value.UserPassword
                    }
                });
                if (result.Body.@return == "0" )
                {
                    //db.UpdatePayment("پرداخت شده", RefId, SaleRefrenceId, payment_id.id);
                    Console.WriteLine("پرداخت شما با موفقیت انجام شد" + "<br />" + "شماره پیگیری تراکنش: " + SaleRefrenceId);
                    return true;
                }
                else
                {
                    throw new Exception("پرداخت آنلاین با خطا مواجه شده است.");
                }

            }
            catch
            {
                throw new Exception("خطا در برقراری ارتباط با درگاه بانک ملت");
            }
        }

        void BypassCertificateError()
        {
            ServicePointManager.ServerCertificateValidationCallback +=
                delegate (
                    Object sender1,
                    X509Certificate certificate,
                    X509Chain chain,
                    SslPolicyErrors sslPolicyErrors)
                {
                    return true;
                };
        }
        public string SetDefaultDate()
        {
            return DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString().PadLeft(2, '0') + DateTime.Now.Day.ToString().PadLeft(2, '0');
        }
        public string SetDefaultTime()
        {
            return DateTime.Now.Hour.ToString().PadLeft(2, '0') + DateTime.Now.Minute.ToString().PadLeft(2, '0') + DateTime.Now.Second.ToString().PadLeft(2, '0');
        }
    }
}