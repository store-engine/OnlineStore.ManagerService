using MediatR;

namespace OnlineStore.ManagerService.Core.Handlers.GetAllShops;

public class GetAllShopsRequest: IRequest<IQueryable<GetAllShopsResponse>>
{
}