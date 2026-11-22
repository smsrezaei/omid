using Infrastructure.Contracts.Payment;
using Infrastructure.Contracts.Payment.Model;
using JibitPaymentGateway.Config;
using JibitPaymentGateway.Contract;
using JibitPaymentGateway.Model;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace JibitPaymentGateway;

public class JibitPaymentGateway : IJibitPaymentGateway
{
    private readonly ILogger<JibitPaymentGateway> _logger;
    private readonly IOptions<JibitConfig> _options;
    private readonly IHttpClientFactory _clientFactory;

    public JibitPaymentGateway(ILogger<JibitPaymentGateway> logger, IOptions<JibitConfig> options, IHttpClientFactory clientFactory)
    {
        _logger = logger;
        _options = options;
        _clientFactory = clientFactory;
    }
    public async Task<JibitCredentialResponse> GetCredentionalAsync(JibitCredentialRequest credentionalRequest)
    {
        //todo : memory cache for 1 hour
        using var client = _clientFactory.CreateClient();
        client.BaseAddress = new Uri (_options.Value.JibitTokenUrl.ToString());
        var content = new StringContent(
            System.Text.Json.JsonSerializer.Serialize(new { apiKey = _options.Value.JibitKey, secretKey = _options.Value.JibitPassword , scopes = new string[] { "VARIZ_PID", "AUG_STATEMENT_VARIZ" } }),
            Encoding.UTF8,
            Application.Json);

        var request = new HttpRequestMessage()
        {
            RequestUri = new Uri(_options.Value.JibitTokenUrl),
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
            var data = JsonDocument.Parse(responseContent);
            return new JibitCredentialResponse { Token = data.RootElement[0].GetString() };
        }
        return null; 
    }
    public async Task<JibitTransactionResponse> TransactionRequestAsync(JibitTransactionRequest transactionRequest)
    {
        using var httpClient = _clientFactory.CreateClient();
        
        var getPurchase = new
        {
            amount = (int)(transactionRequest.Amount),
            callbackUrl = transactionRequest.CallbackUrl,
            clientReferenceNumber = transactionRequest.ClientReferenceNumber,
            currency = "IRR",
            payerMobileNumber = transactionRequest.MobileNumber ,
            description = $"{transactionRequest.Description} سامانه معاملات Daric" ,
            payerCardNumber = transactionRequest.CardNumber
        };
        httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", (await this.GetCredentionalAsync(new JibitCredentialRequest())).Token);
        var reqBody = JsonConvert.SerializeObject(getPurchase);

        _logger.LogInformation($@"[Jibit] credit charge body {reqBody}");

        StringContent content = new StringContent(reqBody, Encoding.UTF8, "application/json");
        using var response = await httpClient.PostAsync(_options.Value.JibitPayUrl, content);

        string apiResponse = await response.Content.ReadAsStringAsync();
        _logger.LogInformation("Jibit Deposit Purchase " + apiResponse);

        var requestPaymentstatus = JsonConvert.DeserializeObject<JibitTransactionResponse>(apiResponse);

        return requestPaymentstatus;
        
    }
    public async Task<JibitVerifyResponse> VerifyRequestAsync(JibitVerifyRequest verifyRequest)
    {
        using var httpClient = _clientFactory.CreateClient();
        httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", (await this.GetCredentionalAsync(new JibitCredentialRequest())).Token);
        using var response = await httpClient.GetAsync(_options.Value.JibitVerifyUrl.Replace("{iban}", verifyRequest.AccountNumber).Replace("{referenceNumber}", verifyRequest.ReferenceNumber));
        var verifyPaymentstatus = JsonConvert.DeserializeObject<JibitVerifyResponse>(await response.Content.ReadAsStringAsync());
        return verifyPaymentstatus;
    }
}
