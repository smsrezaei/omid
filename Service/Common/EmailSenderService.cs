using AutoMapper;
using Infrastructure.Contracts;
using Infrastructure.Contracts.Service;
using MailKitEmailSender;
using Repository.ECommerce.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Common;

public class EmailSenderService : IEmailSenderService
{
    private readonly IEmailService _emailService;

    public EmailSenderService(IEmailService emailService)
    {
        _emailService = emailService;
    }

    public async Task Send(string to, string subject, string html, string from = null)
    {
            await _emailService.Send(to, subject, html, from);
    }
}
