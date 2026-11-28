using MediatR;

namespace OnlineStore.ManagerService.Core.Handlers.DeleteShops;

public class DeleteShopsRequest: IRequest<DeleteShopsResponse>
{
    public Guid[] Ids { get; set; }
}