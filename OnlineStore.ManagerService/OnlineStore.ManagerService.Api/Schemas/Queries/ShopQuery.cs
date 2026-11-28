using HotChocolate.Authorization;
using MediatR;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.ManagerService.Api.Constants;
using OnlineStore.ManagerService.Core.Handlers.GetAllShops;
using OnlineStore.ManagerService.Core.Handlers.GetAllUsersInShop;
using OnlineStore.ManagerService.Core.Handlers.GetShops;

namespace OnlineStore.ManagerService.Api.Schemas.Queries;

[ExtendObjectType(ServiceConstants.CommonQueryType)]
public class ShopQuery
{
    private readonly IMediator _mediator;

    public ShopQuery(IMediator mediator)
    {
        _mediator = mediator;
    }

    [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = 50, MaxPageSize = 100)]
    public async Task<IEnumerable<ShopResponse>> GetShopsAsync(CancellationToken cancellationToken)
    {
        return await _mediator.Send(new GetShopsQuery(), cancellationToken);
    }

    [Authorize(Roles = new[] { UserRoles.Admin, UserRoles.User, UserRoles.Manager })]
    [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = 10)]
    public async Task<IQueryable<GetAllShopsResponse>> GetAllShopsAsync(CancellationToken cancellationToken)
    {
        return await _mediator.Send(new GetAllShopsRequest(), cancellationToken);
    }

    [Authorize(Roles = new[] { UserRoles.Admin, UserRoles.User, UserRoles.Manager })]
    public async Task<IQueryable<GetAllUsersInShopResponse>> GetAllUsersInShopAsync(GetAllUsersInShopRequest request, CancellationToken cancellationToken)
    {
        return await _mediator.Send(request, cancellationToken);
    }
}
