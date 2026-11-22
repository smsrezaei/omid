using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Contracts
{
    public interface ISMSSender
    {
        string ApiKey { get; }
        Task <bool> SendSMS(string phoneNumber, string message);
    }
}
