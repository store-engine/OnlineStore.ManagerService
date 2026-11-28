//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Logging;
//using OnlineStore.ManagerService.DataAccess;

//namespace OnlineStore.ManagerService.Core.Handlers.CheckAccessToShop;

//public class CheckAccessToShopHandler : IRequestHandler<GetAccessRequest, GetAccessResponse>
//{
//    private readonly ManagerDbContext _dbContext;
//    private readonly ILogger<CheckAccessToShopHandler> _logger;

//    public CheckAccessToShopHandler(IServiceProvider serviceProvider, ILogger<CheckAccessToShopHandler> logger)
//    {
//        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
//                        .CreateScope();
//        _dbContext = serviceScope.ServiceProvider.GetService<ManagerDbContext>();
//        _logger = logger;
//    }

//    public Task<GetAccessResponse> Handle(GetAccessRequest request, CancellationToken cancellationToken)
//    {
//        var shop = _dbContext.Shops.SingleOrDefault(x => x.Name == request.ShopName);
//        if (shop == null)
//        {
//            return Task.FromResult(new GetAccessResponse(false));
//        }

//        if(shop.OwnerId == request.UserId)
//        {
//            return Task.FromResult(new GetAccessResponse(true));
//        }

//        var access = shop.Accesses.SingleOrDefault(x => x.UserId == request.UserId);
//        if (access != null)
//        {
//            return Task.FromResult(new GetAccessResponse(true));
//        }


//        return Task.FromResult(new GetAccessResponse(false));
//    }
//}
