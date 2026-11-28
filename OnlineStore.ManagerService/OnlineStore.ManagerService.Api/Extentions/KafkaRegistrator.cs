using OnlineStore.CommonComponent.Kafka.Models;
using OnlineStore.ManagerService.Core.EventConfiguration;
using OnlineStore.ManagerService.Core.EventSubscribers;

namespace OnlineStore.ManagerService.Api.Extentions;

public static class KafkaRegistrator
{
    public static void AddKafkaService(this WebApplicationBuilder builder)
    {
        //var brokers = Environment.GetEnvironmentVariable("KAFKA_BROKERS");
        //var consumerGroup = Environment.GetEnvironmentVariable("CONSUMER_GROUP");
        //var schemaRegistryUrl = Environment.GetEnvironmentVariable("SCHEMA_REGISTRY_URL");

        //if (string.IsNullOrEmpty(brokers) || string.IsNullOrEmpty(consumerGroup) || string.IsNullOrEmpty(schemaRegistryUrl))
        //{
        //    var kafkaConfig = builder.Configuration.GetSection(nameof(KafkaConfiguration));
        //    builder.Services.AddSingleton<KafkaConfiguration>(kafkaConfig.Get<KafkaConfiguration>()!);
        //}
        //else
        //{
        //    var kafkaConfig = new KafkaConfiguration
        //    {
        //        Brokers = brokers,
        //        ConsumerGroup = consumerGroup,
        //        SchemaRegistryUrl = schemaRegistryUrl
        //    };
        //    builder.Services.AddSingleton<KafkaConfiguration>(kafkaConfig);
        //}

        var kafkaConfig = builder.Configuration.GetSection(nameof(KafkaConfiguration));

        kafkaConfig["Brokers"] = Environment.GetEnvironmentVariable("KAFKA_BROKERS") ?? "kafka:9092";
        kafkaConfig["SchemaRegistryUrl"] = Environment.GetEnvironmentVariable("SCHEMA_REGISTRY_URL") ?? "http://host.docker.internal:8081/";

        builder.Services.AddSingleton<KafkaConfiguration>(kafkaConfig.Get<KafkaConfiguration>()!);
        builder.Services.Configure<KafkaConfiguration>(kafkaConfig);

        builder.Services
                .AddSilverback()
                .WithConnectionToMessageBroker(
                    options => options
                        .AddKafka())
                .AddEndpointsConfigurator<EndpointsConfigurator>()
                .AddSingletonSubscriber<AuthSubscriber>();
    }
}
