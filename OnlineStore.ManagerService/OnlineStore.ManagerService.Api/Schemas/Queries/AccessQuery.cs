using HotChocolate.Authorization;
using MediatR;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.ManagerService.Api.Constants;
//using OnlineStore.ManagerService.Core.Handlers.CheckAccessToShop;

namespace OnlineStore.ManagerService.Api.Schemas.Queries;

[ExtendObjectType(ServiceConstants.CommonQueryType)]
public class AccessQuery
{
    private readonly IMediator _mediator;

    public AccessQuery(IMediator mediator)
    {
        _mediator = mediator;
    }

    //[Authorize(Roles = new[] { UserRoles.Admin, UserRoles.Manager })]
    //public async Task<GetAccessResponse> CheckAccessToShopAsync(GetAccessRequest request, CancellationToken cancellationToken)
    //{
    //    return await _mediator.Send(request, cancellationToken);
    //}
}
