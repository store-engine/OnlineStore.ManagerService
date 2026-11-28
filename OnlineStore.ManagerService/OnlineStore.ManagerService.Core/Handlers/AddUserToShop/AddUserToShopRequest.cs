using MediatR;

namespace OnlineStore.ManagerService.Core.Handlers.AddUserToShop;

public class AddUserToShopRequest: IRequest<AddUserToShopResponse>
{
    public required string ShopName { get; set; }
    public required string Email { get; set; }
}