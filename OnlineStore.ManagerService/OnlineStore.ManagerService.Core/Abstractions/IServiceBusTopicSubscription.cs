namespace OnlineStore.ManagerService.Core.Abstractions;

public interface IServiceBusTopicSubscription
{
    Task RegisterOnMessageHandlerAndReceiveMessages();
    Task CloseSubscriptionClientAsync();
}