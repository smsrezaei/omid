using Infrastructure.Contracts.Payment;
using Infrastructure.Contracts.Payment.Model;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json;
using SadadPaymentGateway.Config;
using SadadPaymentGateway.Contract;
using SadadPaymentGateway.Model;
using System.Text;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace SadadPaymentGateway;

public class SadadPaymentGateway : ISadadPaymentGateway
{
    private readonly ILogger<SadadPaymentGateway> _logger;
    private readonly IOptions<SadadConfig> _options;
    private readonly IHttpClientFactory _clientFactory;

    public SadadPaymentGateway(ILogger<SadadPaymentGateway> logger, IOptions<SadadConfig> options, IHttpClientFactory clientFactory)
    {
        _logger = logger;
        _options = options;
        _clientFactory = clientFactory;
    }

    public async Task<SadadCredentialResponse> GetCredentionalAsync(SadadCredentialRequest credentionalRequest)
    {
        throw new NotImplementedException();
    }

    public async Task<SadadTransactionResponse> TransactionRequestAsync(SadadTransactionRequest transactionRequest)
    {
        transactionRequest.TerminalId = _options.Value.SadadTerminalId;
        transactionRequest.ReturnUrl = _options.Value.SadadRedirectUrl;
        transactionRequest.MerchantId = _options.Value.SadadMerchantId;
        transactionRequest.LocalDateTime = DateTime.Now;
        transactionRequest.TerminalKey = _options.Value.SadadTerminalKey;
        //todo : transactionRequest.SignData

        using var client = _clientFactory.CreateClient();
        client.BaseAddress = new Uri(_options.Value.SadadPaymentApiUrl.ToString());
        var content = new StringContent(
            System.Text.Json.JsonSerializer.Serialize(transactionRequest),
            Encoding.UTF8,
            Application.Json);

        var request = new HttpRequestMessage()
        {
            RequestUri = new Uri(_options.Value.SadadPaymentApiUrl),
            Method = HttpMethod.Post,
            Headers =
            {
                { HeaderNames.Accept, "*/*" },
                { HeaderNames.ContentType , "application/json" },
            },
            Content = content
        };

        var response = await client.SendAsync(request);
        if (response.IsSuccessStatusCode)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            var data = JsonConvert.DeserializeObject<SadadTransactionResponse>(responseContent);
            return data;
        }
        return null ; 
    }

    public async Task<SadadVerifyResponse> VerifyRequestAsync(SadadVerifyRequest verifyRequest)
    {
        using var client = _clientFactory.CreateClient();
        client.BaseAddress = new Uri(_options.Value.SadadVerifyApiUrl.ToString());
        var content = new StringContent(
            System.Text.Json.JsonSerializer.Serialize(verifyRequest),
            Encoding.UTF8,
            Application.Json);

        var request = new HttpRequestMessage()
        {
            RequestUri = new Uri(_options.Value.SadadVerifyApiUrl),
            Method = HttpMethod.Post,
            Headers =
            {
                { HeaderNames.Accept, "*/*" },
                { HeaderNames.ContentType , "application/json" },
            },
            Content = content
        };

        var response = await client.SendAsync(request);
        if (response.IsSuccessStatusCode)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            var data = JsonConvert.DeserializeObject<SadadVerifyResponse>(responseContent);
            return data;
        }
        return null;
    }
}
