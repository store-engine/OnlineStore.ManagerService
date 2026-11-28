//using Events.ShopModels;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.CommonComponent.Auth;
using OnlineStore.CommonComponent.Kafka.Events.ShopEvents;
using OnlineStore.ManagerService.Core.Abstractions;
using OnlineStore.ManagerService.Core.Exceptions.Shop;
using OnlineStore.ManagerService.Core.Exceptions.User;
using OnlineStore.ManagerService.DataAccess;

namespace OnlineStore.ManagerService.Core.Handlers.DeleteShops;

public class DeleteShopsHandler: IRequestHandler<DeleteShopsRequest, DeleteShopsResponse>
{
    private readonly ManagerDbContext _dbContext;
    private readonly AuthUserService _authService;
    private readonly ILogger<DeleteShopsHandler> _logger;
    private readonly IProduserServiceWrapper _produserService;

    public DeleteShopsHandler(
        IServiceProvider serviceProvider,
        AuthUserService authService, 
        ILogger<DeleteShopsHandler> logger,
        IProduserServiceWrapper produserService)
    {
        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                       .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ManagerDbContext>();
        _authService = authService;
        _logger = logger;
        _produserService = produserService;
    }

    public async Task<DeleteShopsResponse> Handle(DeleteShopsRequest request, CancellationToken cancellationToken)
    {
        var authUser = _authService.AuthUser;

        var shops = _dbContext.Shops.Where(x => request.Ids.Contains(x.Id)).ToList();
        foreach (var shop in shops)
        {
            if (shop.OwnerId != authUser.UserId)
            {
                throw new ShopNotFoundError("Shop not found");
            }
        }

        var user = _dbContext.Users.SingleOrDefault(x => x.Id == authUser.UserId && x.Email == authUser.Email);
        if (user == null)
        {
            throw new UserNotFoundError("User not found");
        }

        foreach (var shop in shops)
        {
            shop.IsDeleted = true;
            shop.IsPublic = false;

            var shopUpdateEvents = new ShopEvent
            {
                ShopId = shop.Id,
                IsPublic = shop.IsPublic,
                Name = shop.Name,
                IsDeleted = shop.IsDeleted
            };

            var produserResult = await _produserService.ProduceAsync(shopUpdateEvents);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new DeleteShopsResponse(true);
    }
}
