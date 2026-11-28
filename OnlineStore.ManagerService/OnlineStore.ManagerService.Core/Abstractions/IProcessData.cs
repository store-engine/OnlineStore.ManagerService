namespace OnlineStore.ManagerService.Core.Abstractions;

public interface IProcessData
{
    public void Handle(string jsonPayload, string typeName);
}