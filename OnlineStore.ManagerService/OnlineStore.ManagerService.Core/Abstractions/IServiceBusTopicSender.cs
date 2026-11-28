namespace OnlineStore.ManagerService.Core.Abstractions;

public interface IServiceBusTopicSender
{
    public Task SendMessage<T>(T payload) where T : class;
}
