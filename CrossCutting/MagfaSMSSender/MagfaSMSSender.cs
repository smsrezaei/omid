using Infrastructure.Contracts;
using MagfaSMSSender.Config;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using System.Net.Http;
using static System.Net.Mime.MediaTypeNames;
using System.Text;
using System.Text.Json;
using System.Net.Http.Headers;
using Nest;
using RestSharp;
using System.Net;
using System.Reflection.PortableExecutable;
using System;
using Newtonsoft.Json;
using System.Reflection;

namespace MagfaSMSSender;

public class MagfaSMSSender : ISMSSender
{
    private readonly IOptions<MagfaConfiguration> _options;
    private readonly IHttpClientFactory _clientFactory;

    public MagfaSMSSender(IOptions<MagfaConfiguration> options, IHttpClientFactory clientFactory)
    {
        _options = options;
        _clientFactory = clientFactory;
    }

    public string ApiKey => throw new NotImplementedException();

    public async Task<bool> SendSMS(string phoneNumber, string message)
    {
            var options = new RestClientOptions(_options.Value.EndPointUrl)
            {
                ThrowOnAnyError = true
            };
            var client = new RestClient(options);
            var request = new RestRequest();
            request.RequestFormat = DataFormat.Json;

            // Headers
            request.AddHeader("Authorization", "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(_options.Value.Username + ":" + _options.Value.Password)));
            request.AddHeader("cache-control", "no-cache");
            request.AddHeader("accept", "application/json");

            // Body
            var body = new Message();
            body.senders = new string[] { _options.Value.Number };
            body.recipients = new string[] { phoneNumber };
            body.messages = new string[] { _options.Value.Template.Replace("[CODE]",message) };
            request.AddBody(JsonConvert.SerializeObject(body));

            // Execute                               
            var response = await client.PostAsync(request);
            var result = JsonConvert.DeserializeObject<ResponseMessage>(response.Content);

        if (result.status == 0)
            return true;

        throw new Exception($"Status code: {response.StatusCode}, Error: {result.status}");
    }
}
//////////////////////////////////////
//var url = $"https://sms.magfa.com/api/http/sms/v1?service=enqueue&username={_options.Value.Username}&password={_options.Value.Password}&domain=magfa&from={_options.Value.Number}&to={phoneNumber}&text={message}";

//var result = "";
//try
//{
//    var httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
//    httpWebRequest.AllowAutoRedirect = true;
//    httpWebRequest.ContentType = "application/json";
//    httpWebRequest.Method = "GET";
//    var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
//    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
//    {
//        result = streamReader.ReadToEnd();
//    }
//}
//catch (WebException ex)
//{
//    using (StreamReader streamReader = new StreamReader(ex.Response.GetResponseStream()))
//    {
//        result = streamReader.ReadToEnd();
//    }
//}

//return result.Length > 0 ;
///////////////////////////////////

//var client = _clientFactory.CreateClient();

//var content = new StringContent(
//    JsonSerializer.Serialize(new Message { senders = _options.Value.Number , messages =message , recipients = phoneNumber  }),
//    Encoding.UTF8,
//    Application.Json);

//var request = new HttpRequestMessage()
//{
//    RequestUri = new Uri(_options.Value.EndPointUrl),
//    Method = HttpMethod.Post,
//    Headers =
//    {
//        { HeaderNames.Accept, "*/*" },
//        //{ HeaderNames.ContentType , "application/json" },
//        { HeaderNames.Authorization , "Basic "+ Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(_options.Value.Username+":"+_options.Value.Password))}
//    },
//    Content = content
//};
//var response = await client.SendAsync(request);
//if (response.IsSuccessStatusCode)
//{
//    var responseContent = await response.Content.ReadAsStringAsync();
//    var data = JsonDocument.Parse(responseContent);
//    return true;
//}

//throw new ApplicationException($"Status code: {response.StatusCode}, Error: {response.ReasonPhrase}");