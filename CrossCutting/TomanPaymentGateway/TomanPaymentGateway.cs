using Infrastructure.Contracts.Payment;
using Infrastructure.Contracts.Payment.Model;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json;
using TomanPaymentGateway.Config;
using TomanPaymentGateway.Contract;
using TomanPaymentGateway.Model;
using static System.Net.Mime.MediaTypeNames;

namespace TomanPaymentGateway;

public class TomanPaymentGateway : ITomanPaymentGateway
{
    private readonly ILogger<TomanPaymentGateway> _logger;
    private readonly IOptions<TomanConfig> _options;
    private readonly IHttpClientFactory _clientFactory;

    public TomanPaymentGateway(ILogger<TomanPaymentGateway> logger, IOptions<TomanConfig> options, IHttpClientFactory clientFactory)
    {
        _logger = logger;
        _options = options;
        _clientFactory = clientFactory;
    }
    public async Task<TomanCredentialResponse> GetCredentionalAsync(TomanCredentialRequest credentionalRequest)
    {
        credentionalRequest.Client_id = _options.Value.TomanClient_id;
        credentionalRequest.Client_secret = _options.Value.TomanClient_secret;
        credentionalRequest.Username = _options.Value.TomanUsername;
        credentionalRequest.Password = _options.Value.TomanPassword;
        credentionalRequest.Grant_type = "password";
        credentionalRequest.Scope = _options.Value.Scope;

        //todo : memory cache for 30 min
        using var client = _clientFactory.CreateClient();
        client.BaseAddress = new Uri(_options.Value.TokenApiUrl.ToString());
        var content = new StringContent(
            System.Text.Json.JsonSerializer.Serialize(credentionalRequest),
            Encoding.UTF8,
            Application.FormUrlEncoded);

        var request = new HttpRequestMessage()
        {
            RequestUri = new Uri(_options.Value.TokenApiUrl),
            Method = HttpMethod.Post,
            Headers =
            {
                { HeaderNames.Accept, "*/*" },
                { HeaderNames.ContentType , "application/x-www-form-urlencoded" },
            },
            Content = content
        };

        var response = await client.SendAsync(request);
        if (response.IsSuccessStatusCode)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            var data = JsonConvert.DeserializeObject<TomanCredentialResponse>(responseContent);
            return data;
        }
        return null;
    }

    public async Task<TomanTransactionResponse> TransactionRequestAsync(TomanTransactionRequest transactionRequest)
    {
        transactionRequest.Callback_url = _options.Value.TomanCallbackUrl;
        transactionRequest.Uuid = Guid.NewGuid().ToString();
        // transactionRequest.Terminal_number //todo : fix this
        using var httpClient = _clientFactory.CreateClient();

        httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", (await this.GetCredentionalAsync(new TomanCredentialRequest())).Access_token);
        var reqBody = JsonConvert.SerializeObject(transactionRequest);

        _logger.LogInformation($@" credit charge body {reqBody}");

        StringContent content = new StringContent(reqBody, Encoding.UTF8, "application/json");
        using var response = await httpClient.PostAsync(_options.Value.SattlementUrl, content);

        string apiResponse = await response.Content.ReadAsStringAsync();
        _logger.LogInformation(" Deposit Purchase " + apiResponse);

        var requestPaymentstatus = JsonConvert.DeserializeObject<TomanTransactionResponse>(apiResponse);

        return requestPaymentstatus;
    }

    public async Task<TomanVerifyResponse> VerifyRequestAsync(TomanVerifyRequest verifyRequest)
    {
        using var httpClient = _clientFactory.CreateClient();
        httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", (await this.GetCredentionalAsync(new TomanCredentialRequest())).Access_token);
        using var response = await httpClient.GetAsync($"{_options.Value.BaseUrl}/payments/PAYMENT_UUID/verify".Replace("PAYMENT_UUID", verifyRequest.Uuid));
        var verifyPaymentstatus = JsonConvert.DeserializeObject<TomanVerifyResponse>(await response.Content.ReadAsStringAsync());
        return verifyPaymentstatus;
    }
}
