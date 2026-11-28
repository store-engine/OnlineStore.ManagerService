using Confluent.Kafka;
//using Confluent.SchemaRegistry;
//using Events.ShopModels;
//using Events.UserModels;
using Microsoft.Extensions.Options;
using Microsoft.FeatureManagement;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.CommonComponent.Kafka.Events;
using OnlineStore.CommonComponent.Kafka.Events.ShopEvents;
using OnlineStore.CommonComponent.Kafka.Events.UserEvent;
using OnlineStore.CommonComponent.Kafka.Models;
using Silverback.Messaging.Configuration;

namespace OnlineStore.ManagerService.Core.EventConfiguration;

public class EndpointsConfigurator : IEndpointsConfigurator
{
    private readonly KafkaConfiguration _kafkaConfiguration;
    private readonly IFeatureManager _featureManager;

    public EndpointsConfigurator(IFeatureManager featureManager, KafkaConfiguration kafkaConfiguration)
    {
        _kafkaConfiguration = kafkaConfiguration ?? throw new ArgumentNullException(nameof(kafkaConfiguration));
        _featureManager = featureManager;
    }

    public void Configure(IEndpointsConfigurationBuilder builder)
    {
        if (_featureManager.IsEnabledAsync(FeatureFlags.Kafka).Result)
        {
            builder
                .AddKafkaEndpoints(
                    endpoints => endpoints

                        // Configure the properties needed by all consumers/producers
                        .Configure(
                            config =>
                            {
                                // The bootstrap server address is needed to connect
                                config.BootstrapServers =
                                    $"PLAINTEXT://{_kafkaConfiguration.Brokers}";
                            })

                        // Consume the AvroMessage from "auth-service.users" topic
                        .AddInbound<EmailConfermedEvent>(
                            endpoint => endpoint
                                .ConsumeFrom(CommonEventHelper<EmailConfermedEvent>.GetTopicName())
                                .DeserializeJsonUsingNewtonsoft(x => x.UseFixedType<EmailConfermedEvent>())
                                //// Configure Avro deserialization
                                //.DeserializeAvro(
                                //    avro => avro.Configure(
                                //        schemaRegistry =>
                                //        {
                                //            schemaRegistry.Url = _kafkaConfiguration.SchemaRegistryUrl;
                                //        }))
                                .Configure(
                                    config =>
                                    {
                                        // The consumer needs at least the bootstrap
                                        // server address and a group id to be able
                                        // to connect
                                        config.GroupId = _kafkaConfiguration.ConsumerGroup;

                                        // AutoOffsetReset.Earliest means that the
                                        // consumer must start consuming from the
                                        // beginning of the topic, if no offset was
                                        // stored for this consumer group
                                        config.AutoOffsetReset =
                                            AutoOffsetReset.Earliest;
                                    })
                                .OnError(policy => policy.Retry(5)))
                        .AddInbound<UserRoleUpdatedEvent>(
                            endpoint => endpoint
                                .ConsumeFrom(CommonEventHelper<UserRoleUpdatedEvent>.GetTopicName())
                                .DeserializeJsonUsingNewtonsoft(x => x.UseFixedType<UserRoleUpdatedEvent>())
                                // Configure Avro deserialization
                                //.DeserializeAvro(
                                //    avro => avro.Configure(
                                //        schemaRegistry =>
                                //        {
                                //            schemaRegistry.Url = _kafkaConfiguration.SchemaRegistryUrl;
                                //        }))
                                .Configure(
                                    config =>
                                    {
                                        // The consumer needs at least the bootstrap
                                        // server address and a group id to be able
                                        // to connect
                                        config.GroupId = _kafkaConfiguration.ConsumerGroup;

                                        // AutoOffsetReset.Earliest means that the
                                        // consumer must start consuming from the
                                        // beginning of the topic, if no offset was
                                        // stored for this consumer group
                                        config.AutoOffsetReset =
                                            AutoOffsetReset.Earliest;
                                    })
                        )
                        .AddOutbound<ShopEvent>(
                            endpoint => endpoint
                                .ProduceTo(CommonEventHelper<ShopEvent>.GetTopicName())
                                .SerializeAsJsonUsingNewtonsoft()
                        //// Configure Avro serialization
                        //.SerializeAsAvro(
                        //    avro => avro.Configure(
                        //        schemaRegistry =>
                        //        {
                        //            schemaRegistry.Url = _kafkaConfiguration.SchemaRegistryUrl;
                        //        },
                        //        serializer =>
                        //        {
                        //            serializer.AutoRegisterSchemas = true;
                        //        }))
                        )
                //.AddOutbound<ShopUpdatedEvent>(
                //    endpoint => endpoint
                //        .ProduceTo(CommonEventHelper<ShopUpdatedEvent>.GetTopicName())
                //        .SerializeAsJsonUsingNewtonsoft()
                ////.SerializeAsJson(serializer => serializer
                ////    .UseFixedType<ShopUpdatedEvent>())
                ////// Configure Avro serialization
                ////.SerializeAsAvro(
                ////    avro => avro.Configure(
                ////        schemaRegistry =>
                ////        {
                ////            schemaRegistry.Url = _kafkaConfiguration.SchemaRegistryUrl;
                ////        },
                ////        serializer =>
                ////        {
                ////            serializer.AutoRegisterSchemas = true;
                ////        }
                ////    )
                ////)
                //)
                //.AddOutbound<Person>(endpoint => endpoint
                //        .ProduceTo("Person-topic")
                //        .SerializeAsJsonUsingNewtonsoft())
                //.AddOutbound<Human>(endpoint => endpoint
                //        .ProduceTo("Person-topic")
                //        .SerializeAsJsonUsingNewtonsoft())
                );
        }
    }
}