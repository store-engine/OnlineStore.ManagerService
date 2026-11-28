using MediatR;

namespace OnlineStore.ManagerService.Core.Handlers.RemoveUserFromShop;

public class RemoveUserFromShopRequest: IRequest<RemoveUserFromShopResponse>
{
    public required string ShopName { get; set; }
    public required string Email { get; set; }
}