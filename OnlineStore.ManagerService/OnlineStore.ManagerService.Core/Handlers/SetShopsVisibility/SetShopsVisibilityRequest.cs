using MediatR;

namespace OnlineStore.ManagerService.Core.Handlers.SetShopsVisibility;

public class SetShopsVisibilityRequest: IRequest<SetShopsVisibilityResponse>
{
    public required Guid[] Ids { get; set; }
    public bool IsPublic { get; set; }
}