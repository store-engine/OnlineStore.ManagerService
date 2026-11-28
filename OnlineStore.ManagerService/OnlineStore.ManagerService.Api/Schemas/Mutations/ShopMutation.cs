using HotChocolate.Authorization;
using MediatR;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.ManagerService.Api.Constants;
using OnlineStore.ManagerService.Core.Handlers.AddUserToShop;
using OnlineStore.ManagerService.Core.Handlers.CreateShop;
using OnlineStore.ManagerService.Core.Handlers.DeleteShops;
using OnlineStore.ManagerService.Core.Handlers.RemoveUserFromShop;
using OnlineStore.ManagerService.Core.Handlers.SetShopsVisibility;
using OnlineStore.ManagerService.Core.Handlers.UpdateShop;

namespace OnlineStore.ManagerService.Api.Schemas.Mutations;

[ExtendObjectType(ServiceConstants.CommonMutationType)]
[Authorize(Roles = new[] { UserRoles.Admin, UserRoles.User, UserRoles.Manager })]
public class ShopMutation
{
    private readonly IMediator _mediator;

    public ShopMutation(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<CreateShopResponse> CreateShopAsync(CreateShopRequest request, CancellationToken cancellationToken)
    {
        return await _mediator.Send(request, cancellationToken);
    }

    public async Task<AddUserToShopResponse> AddUserToShopAsync(AddUserToShopRequest request, CancellationToken cancellationToken)
    {
        return await _mediator.Send(request, cancellationToken);
    }

    public async Task<RemoveUserFromShopResponse> RemoveUserFromShopAsync(RemoveUserFromShopRequest request, CancellationToken cancellationToken)
    {
        return await _mediator.Send(request, cancellationToken);
    }

    public async Task<SetShopsVisibilityResponse> SetShopsVisibilityAsync(SetShopsVisibilityRequest request, CancellationToken cancellationToken)
    {
        return await _mediator.Send(request, cancellationToken);
    }

    public async Task<DeleteShopsResponse> DeleteShopsAsync(DeleteShopsRequest request, CancellationToken cancellationToken)
    {
        return await _mediator.Send(request, cancellationToken);
    }

    public async Task<UpdateShopResponse> UpdateShopAsync(UpdateShopRequest request, CancellationToken cancellationToken)
    {
        return await _mediator.Send(request, cancellationToken);
    }
}
