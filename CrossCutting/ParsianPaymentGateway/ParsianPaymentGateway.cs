using Microsoft.Extensions.Options;
using ParsianConfirmService;
using ParsianPaymentGateway.Config;
using ParsianPaymentGateway.Contract;
using ParsianPaymentGateway.Model;
using ParsianSaleService;
using System.ServiceModel;

namespace ParsianPaymentGateway;

public class ParsianPaymentGateway : IParsianPaymentGateway
{
    private readonly IOptions<ParsianServiceConfig> _option;

    public ParsianPaymentGateway(IOptions<ParsianServiceConfig> option) { 
        _option = option;
    }

    public async Task<PaymentRequestResponseModel> PaymentRequest(PaymentRequestModel model)
    {
        SaleServiceSoapClient _service = new SaleServiceSoapClient(SaleServiceSoapClient.EndpointConfiguration.SaleServiceSoap);

        var requestData = new ClientSaleRequestData
        {
            AdditionalData = model.AdditionalData,
            Amount = model.Amount,
            CallBackUrl = model.CallBackUrl,
            LoginAccount = model.LoginAccount ,
            OrderId = model.OrderId,
            Originator = model.Originator
        };
        var result = _service.SalePaymentRequest(requestData);

        return new PaymentRequestResponseModel
        {
            Message = result.Message,
            Status = result.Status,
            Token = result.Token,
            Portal = _option.Value.Portal + result.Token.ToString() + "&orderId=" + model.OrderId
        };
    }

    public async Task<PaymentConfirmResponseModel> ConfirmPayment(string loginAccount, string token)
    {
        ConfirmServiceSoapClient _service = new ConfirmServiceSoapClient(ConfirmServiceSoapClient.EndpointConfiguration.ConfirmServiceSoap);


        // confirm request
        var result = _service.ConfirmPayment(new ClientConfirmRequestData { LoginAccount = loginAccount, Token = long.Parse(token) });
        
        return new PaymentConfirmResponseModel
        {
            CardNumberMasked = result.CardNumberMasked,
            
            Status = result.Status,
            RRN = result.RRN,
            Token = result.Token,
        };
    }

}