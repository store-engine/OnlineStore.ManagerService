using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OnlineStore.CommonComponent.Kafka.Events;
using OnlineStore.CommonComponent.Kafka.Models;
using OnlineStore.ManagerService.Core.Abstractions;
using System.Text;
using Microsoft.Extensions.Configuration;
using OnlineStore.CommonComponent.Kafka.Events.UserEvent;

namespace OnlineStore.ManagerService.Core.ServiceBusMessaging;

public class ServiceBusTopicSubscription : IServiceBusTopicSubscription
{
    private readonly IProcessData _processData;
    private readonly IConfiguration _configuration;
    private readonly ServiceBusClient _serviceBusClient;
    private readonly List<ServiceBusProcessor> _serviceBusProcessors;
    private readonly KafkaConfiguration _kafkaConfiguration;

    private readonly ILogger _logger;

    public ServiceBusTopicSubscription(IProcessData processData,
        IConfiguration configuration,
        ILogger<ServiceBusTopicSubscription> logger,
        IOptions<KafkaConfiguration> kafkaConfigurationOptions)
    {
        _processData = processData;
        _configuration = configuration;
        _logger = logger;
        _kafkaConfiguration = kafkaConfigurationOptions?.Value ?? throw new ArgumentException(nameof(kafkaConfigurationOptions));

        _serviceBusClient = new ServiceBusClient(Environment.GetEnvironmentVariable("SERVICE_BUS_CONNECTION_STRING"));
        //_serviceBusClient = new ServiceBusClient(_configuration["ServiceBusConnectionString"]);
       
        _serviceBusProcessors = new List<ServiceBusProcessor>();

        _serviceBusProcessors.Add(_serviceBusClient.CreateProcessor(CommonEventHelper<EmailConfermedEvent>.GetTopicName(), _kafkaConfiguration.ConsumerGroup));
        _serviceBusProcessors.Add(_serviceBusClient.CreateProcessor(CommonEventHelper<UserRoleUpdatedEvent>.GetTopicName(), _kafkaConfiguration.ConsumerGroup));
    }

    public async Task RegisterOnMessageHandlerAndReceiveMessages()
    {
        foreach (var processor in _serviceBusProcessors)
        {
            processor.ProcessMessageAsync += ProcessMessagesAsync;
            processor.ProcessErrorAsync += ExceptionReceivedHandler;

            await processor.StartProcessingAsync();
        }
    }

    private async Task ProcessMessagesAsync(ProcessMessageEventArgs args)
    {
        var message = args.Message;
        var body = Encoding.UTF8.GetString(message.Body);
        var messageType = message.ApplicationProperties["message-type"].ToString();
        _processData.Handle(body, messageType);
        await args.CompleteMessageAsync(message);
    }

    private Task ExceptionReceivedHandler(ProcessErrorEventArgs args)
    {
        _logger.LogError(args.Exception, "Message handler encountered an exception");
        //var context = args.ExceptionReceivedContext;

        //_logger.LogDebug($"- Endpoint: {context.Endpoint}");
        //_logger.LogDebug($"- Entity Path: {context.EntityPath}");
        //_logger.LogDebug($"- Executing Action: {context.Action}");

        return Task.CompletedTask;
    }

    public async Task CloseSubscriptionClientAsync()
    {
        foreach (var processor in _serviceBusProcessors)
        {
            await processor.StopProcessingAsync();
            await processor.DisposeAsync();
        }

        await _serviceBusClient.DisposeAsync();
    }
}