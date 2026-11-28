using MediatR;

namespace OnlineStore.ManagerService.Core.Handlers.UpdateShop;

public class UpdateShopRequest: IRequest<UpdateShopResponse>
{
    public string Name { get; set; }
    public string Description { get; set; }
}