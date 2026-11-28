using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.CommonComponent.Auth;
using OnlineStore.ManagerService.Core.Abstractions;
using OnlineStore.ManagerService.Core.Exceptions.Shop;
using OnlineStore.ManagerService.DataAccess;

namespace OnlineStore.ManagerService.Core.Handlers.UpdateShop;

public class UpdateShopHandler: IRequestHandler<UpdateShopRequest, UpdateShopResponse>
{
    private readonly ManagerDbContext _dbContext;
    private readonly AuthUserService _authService;
    private readonly ILogger<UpdateShopHandler> _logger;
    private readonly IProduserServiceWrapper _produserService;

    public UpdateShopHandler(
        IServiceProvider serviceProvider,
        AuthUserService authService,
        ILogger<UpdateShopHandler> logger,
        IProduserServiceWrapper produserService)
    {
        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                       .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ManagerDbContext>()
                      ?? throw new InvalidOperationException("ManagerDbContext cannot be null");
        _authService = authService;
        _logger = logger;
        _produserService = produserService;
    }

    public async Task<UpdateShopResponse> Handle(UpdateShopRequest request, CancellationToken cancellationToken)
    {
        var authUser = _authService.AuthUser;

        var shop = _dbContext.Shops.SingleOrDefault(x => x.Name == request.Name && x.OwnerId == authUser.UserId);

        if (shop == null)
        {
            throw new ShopNotFoundError("Shop not found");
        }

        shop.Description = request.Description;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new UpdateShopResponse(true);
    }
}
