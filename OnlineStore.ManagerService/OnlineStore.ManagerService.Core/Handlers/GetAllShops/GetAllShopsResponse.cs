namespace OnlineStore.ManagerService.Core.Handlers.GetAllShops;

public class GetAllShopsResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public bool IsPublic { get; set; }
    public bool IsDeleted { get; set; }
    public string Description { get; set; }
    public string OwnerEmail { get; set; }
    public bool IsOwner { get; set; }
}