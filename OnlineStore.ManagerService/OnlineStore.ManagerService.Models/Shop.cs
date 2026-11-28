namespace OnlineStore.ManagerService.Models;

public class Shop
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsPublic { get; set; }
    public Guid OwnerId { get; set; }
    public virtual required User Owner { get; set; }

    public virtual ICollection<ShopAccess>? Accesses { get; set; } = new List<ShopAccess>();
}
