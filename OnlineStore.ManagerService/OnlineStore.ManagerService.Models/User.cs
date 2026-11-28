namespace OnlineStore.ManagerService.Models;

public class User
{
    public Guid Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }

    public virtual IEnumerable<Shop>? Shops { get; set; }
    public virtual ICollection<ShopAccess>? Accesses { get; set; } = new List<ShopAccess>();
}
