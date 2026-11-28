using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.CommonComponent.Auth;
using OnlineStore.CommonComponent.Kafka.Events.ShopEvents;
using OnlineStore.ManagerService.Core.Abstractions;
using OnlineStore.ManagerService.Core.Exceptions.Shop;
using OnlineStore.ManagerService.Core.Exceptions.User;
using OnlineStore.ManagerService.DataAccess;
using OnlineStore.ManagerService.Models;

namespace OnlineStore.ManagerService.Core.Handlers.CreateShop;

public class CreateShopHandler : IRequestHandler<CreateShopRequest, CreateShopResponse>
{

    private readonly ManagerDbContext _dbContext;
    private readonly ILogger<CreateShopHandler> _logger;
    private readonly AuthUserService _authService;
    private readonly IProduserServiceWrapper produserService;

    public CreateShopHandler(
        ILogger<CreateShopHandler> logger,
        IServiceProvider serviceProvider,
        AuthUserService authService,
        IProduserServiceWrapper produserService)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ManagerDbContext>()
                      ?? throw new InvalidOperationException("ManagerDbContext cannot be null");
        this.produserService = produserService;
        _authService = authService;
    }

    public async Task<CreateShopResponse> Handle(CreateShopRequest request, CancellationToken cancellationToken)
    {
        var shop = _dbContext.Shops.SingleOrDefault(x => x.Name == request.Name);
        if (shop != null)
        {
            throw new ShopExistError("Shop with this name already exists");
        }

        var authUser = _authService.AuthUser;
        var user = _dbContext.Users.SingleOrDefault(x => x.Id == authUser.UserId && x.Email == authUser.Email);

        if (user == null)
        {
            throw new UserNotFoundError("User not found");
        }

        var newShop = new Shop
        {
            Name = request.Name,
            Description = request.Description,
            OwnerId = user.Id,
            Owner = user,
            Accesses = new List<ShopAccess>()
        };

        var result = await _dbContext.Shops.AddAsync(newShop, cancellationToken);

        var shopCreateEvent = new ShopEvent
        {
            ShopId = result.Entity.Id,
            Name = request.Name
        };

        if (result.Entity == null)
        {
            throw new ShopCreateError("Shop not created");
        }
        else
        {
            var produserResult = await this.produserService.ProduceAsync(shopCreateEvent);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CreateShopResponse(result.Entity.Id.ToString());
    }
}
