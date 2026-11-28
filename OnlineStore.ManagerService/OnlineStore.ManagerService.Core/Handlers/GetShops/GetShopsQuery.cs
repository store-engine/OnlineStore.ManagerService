using MediatR;

namespace OnlineStore.ManagerService.Core.Handlers.GetShops;

public class GetShopsQuery: IRequest<IEnumerable<ShopResponse>>
{
}