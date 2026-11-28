namespace OnlineStore.ManagerService.Models;

public class ShopAccess
{
    public Guid Id { get; set; }
    public Guid ShopId { get; set; }
    public Guid UserId { get; set; }
    public required string Role { get; set; }

    public virtual Shop? Shop { get; set; }
    public virtual User? User { get; set; }
}
