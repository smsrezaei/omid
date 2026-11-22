using Infrastructure.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kavenegar;

public class SMSSenderKavenegar : ISMSSender
{
    public string ApiKey { get; }

    public SMSSenderKavenegar(string apiKey)
    {
        ApiKey = apiKey;
    }

    public async Task<bool> SendSMS(string phoneNumber, string message)
    {
        Kavenegar.KavenegarApi api = new Kavenegar.KavenegarApi(ApiKey);
        //var result = await api.Send("1000596446", phoneNumber, message);
        api.VerifyLookup(receptor: phoneNumber, token: message, template: "mci-academy-e-learning-otp");
        return true;
    }
}
