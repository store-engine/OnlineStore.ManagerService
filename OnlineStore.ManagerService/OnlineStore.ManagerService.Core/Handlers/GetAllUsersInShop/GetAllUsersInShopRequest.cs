using MediatR;

namespace OnlineStore.ManagerService.Core.Handlers.GetAllUsersInShop;

public class GetAllUsersInShopRequest: IRequest<IQueryable<GetAllUsersInShopResponse>>
{
    public string ShopName { get; set; }
}