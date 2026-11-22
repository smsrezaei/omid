using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Contracts;

public interface IEmailSenderService
{
    public Task Send(string to, string subject, string html, string from = null);
}
