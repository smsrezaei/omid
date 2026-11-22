using AutoMapper;
using Infrastructure.Contracts;
using Infrastructure.Contracts.Service;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQHelper.Contract;
using Service.Common;
using System;
using System.Text;

namespace Presentation.WorkerService;

public interface IScopedProcessingService
{
    Task DoWorkAsync(CancellationToken stoppingToken);
}

public sealed class DefaultScopedProcessingService : IScopedProcessingService
{
    private int _executionCount;
    private readonly ILogger<DefaultScopedProcessingService> _logger;
    private readonly IMapper _mapper;
    private readonly IEmailSenderService _emailSenderService;
    private readonly IProductService _calculateLogService;
    private readonly IFactorService _candlePriceService;
    //private readonly IQueuePool _queueClient;
    public DefaultScopedProcessingService(
        ILogger<DefaultScopedProcessingService> logger
        , IMapper mapper
        , IEmailSenderService emailSenderService 
        //, IQueuePool queueClient
        ,IFactorService candlePriceService
        , IProductService calculateLogService
        )
    {
        _logger = logger;
        _mapper = mapper;
        _emailSenderService = emailSenderService;
        _calculateLogService = calculateLogService;
        _candlePriceService = candlePriceService;
        //_queueClient = queueClient;
    }

    public async Task DoWorkAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            ++_executionCount;
            //await _emailSenderService.Send(to: "sms.rezaei@gmail.com", subject: "hello world", html: "hello world");
            //_queueClient.QueueSubscribe(RabbitMQHelper.Config.VirtualHostType.command, "test", Message_Received);

            //_queueClient.QueuePublish(RabbitMQHelper.Config.VirtualHostType.command, "test", null, "hello world", connectionPool: true);

            _logger.LogInformation(
                "{ServiceName} working, execution count: {Count}",
                nameof(DefaultScopedProcessingService),
                _executionCount);

            await Task.Delay(60_000, stoppingToken);
        }
    }

    private void Message_Received(string body, string header, IModel model)
    {
        Console.WriteLine("Message_Received " + body);
    }
}
    public sealed class ScopedBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ScopedBackgroundService> _logger;

    public ScopedBackgroundService(
        IServiceProvider serviceProvider,
        ILogger<ScopedBackgroundService> logger) =>
        (_serviceProvider, _logger) = (serviceProvider, logger);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            $"{nameof(ScopedBackgroundService)} is running.");

        await DoWorkAsync(stoppingToken);
    }

    private async Task DoWorkAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            $"{nameof(ScopedBackgroundService)} is working.");

        using (IServiceScope scope = _serviceProvider.CreateScope())
        {
            IScopedProcessingService scopedProcessingService =
                scope.ServiceProvider.GetRequiredService<IScopedProcessingService>();

            await scopedProcessingService.DoWorkAsync(stoppingToken);
        }
    }

    public override async Task StopAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            $"{nameof(ScopedBackgroundService)} is stopping.");

        await base.StopAsync(stoppingToken);
    }
}

//https://learn.microsoft.com/en-us/dotnet/core/extensions/scoped-service?pivots=dotnet-6-0