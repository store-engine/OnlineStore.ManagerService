using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.CommonComponent.Auth;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.ManagerService.Core.Exceptions.Shop;
using OnlineStore.ManagerService.Core.Exceptions.User;
using OnlineStore.ManagerService.DataAccess;
using OnlineStore.ManagerService.Models;

namespace OnlineStore.ManagerService.Core.Handlers.AddUserToShop;

public class AddUserToShopHandler : IRequestHandler<AddUserToShopRequest, AddUserToShopResponse>
{
    public readonly ManagerDbContext _dbContext;
    public readonly ILogger<AddUserToShopHandler> _logger;
    private readonly AuthUserService _authService;

    public AddUserToShopHandler(IServiceProvider serviceProvider, ILogger<AddUserToShopHandler> logger, AuthUserService authService)
    {
        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ManagerDbContext>();
        _logger = logger;
        _authService = authService;
    }

    public async Task<AddUserToShopResponse> Handle(AddUserToShopRequest request, CancellationToken cancellationToken)
    {
        var authUser = _authService.AuthUser;
        var curentUser = _dbContext
                            .Users
                            .Include(x => x.Shops)
                            .SingleOrDefault(x => x.Id == authUser.UserId && x.Email == authUser.Email);

        if (curentUser == null)
        {
            throw new UserNotFoundError("User not found");
        }

        var shop = curentUser.Shops?.SingleOrDefault(x => x.Name == request.ShopName);
        if (shop == null)
        {
            throw new ShopNotFoundError("Shop not found");
        }

        var user = _dbContext.Users.SingleOrDefault(x => x.Email == request.Email);
        if (user == null)
        {
            throw new UserNotFoundError("User not found");
        }

        if (shop.OwnerId == user.Id)
        {
            throw new UserIsOwnerError("User is owner");
        }

        var access = shop.Accesses?.SingleOrDefault(x => x.UserId == user.Id);
        if (access != null)
        {
            throw new UserAlreadyAddedError("User already added");
        }

        var listAccess = shop.Accesses != null && shop.Accesses.Any() ? shop.Accesses.ToList() : new List<ShopAccess>();

        listAccess.Add(new ShopAccess
        {
            ShopId = shop.Id,
            UserId = user.Id,
            Role = UserRoles.Manager
        });

        shop.Accesses = listAccess;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AddUserToShopResponse(true);
    }
}
