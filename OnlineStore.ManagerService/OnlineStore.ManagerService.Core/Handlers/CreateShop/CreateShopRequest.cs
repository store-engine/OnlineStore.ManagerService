using MediatR;

namespace OnlineStore.ManagerService.Core.Handlers.CreateShop;

public class CreateShopRequest: IRequest<CreateShopResponse>
{
    public required string Name { get; set; }
    public required string Description { get; set; }
}