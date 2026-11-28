//using Events.ShopModels;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.CommonComponent.Auth;
using OnlineStore.CommonComponent.Kafka.Events.ShopEvents;
using OnlineStore.ManagerService.Core.Abstractions;
//using OnlineStore.ManagerService.Core.EventConfiguration;
using OnlineStore.ManagerService.Core.Exceptions.Shop;
using OnlineStore.ManagerService.Core.Exceptions.User;
using OnlineStore.ManagerService.DataAccess;

namespace OnlineStore.ManagerService.Core.Handlers.SetShopsVisibility;

public class SetShopsVisibilityHandler: IRequestHandler<SetShopsVisibilityRequest, SetShopsVisibilityResponse>
{
    private readonly ILogger<SetShopsVisibilityHandler> _logger;
    private readonly ManagerDbContext _dbContext;
    private readonly AuthUserService _authService;
    private readonly IProduserServiceWrapper produserService;

    public SetShopsVisibilityHandler(
        ILogger<SetShopsVisibilityHandler> logger,
        IServiceProvider serviceProvider,
        AuthUserService authService,
        IProduserServiceWrapper produserService)
    {
        _logger = logger;
        _authService = authService;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ManagerDbContext>();
        _authService = authService;
        this.produserService = produserService;
    }

    public async Task<SetShopsVisibilityResponse> Handle(SetShopsVisibilityRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("SetShopsVisibilityHandler.Handle");

        var authUser = _authService.AuthUser;
        var user = _dbContext.Users.SingleOrDefault(x => x.Id == authUser.UserId && x.Email == authUser.Email);

        if (user == null)
        {
            throw new UserNotFoundError("User not found");
        }

        var shops = _dbContext.Shops.Where(x => request.Ids.Contains(x.Id)).ToList();
        foreach (var shop in shops)
        {
            var access = shop.Accesses?.SingleOrDefault(x => x.UserId == user.Id);
            if (shop.OwnerId != user.Id && access == null)
            {
                throw new UserNotFoundError("User is not owner of shop");
            }
        }

        if (shops.Count != request.Ids.Count())
        {
            throw new ShopNotFoundError("Shop not found");
        }

        foreach (var shop in shops)
        {
            shop.IsPublic = request.IsPublic;

            var shopUpdateEvents = new ShopEvent
            {
                ShopId = shop.Id,
                IsPublic = shop.IsPublic,
                Name = shop.Name,
                IsDeleted = shop.IsDeleted
            };

            var produserResult = await this.produserService.ProduceAsync(shopUpdateEvents);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("SetShopsVisibilityHandler.Handle - Success");

        return new SetShopsVisibilityResponse(true);
    }
}
