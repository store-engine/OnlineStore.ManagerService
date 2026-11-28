using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.CommonComponent.Auth;
using OnlineStore.ManagerService.Core.Exceptions.Shop;
using OnlineStore.ManagerService.Core.Exceptions.User;
using OnlineStore.ManagerService.DataAccess;
using OnlineStore.ManagerService.Models;

namespace OnlineStore.ManagerService.Core.Handlers.RemoveUserFromShop;

public class RemoveUserFromShopHandler: IRequestHandler<RemoveUserFromShopRequest, RemoveUserFromShopResponse>
{
    public readonly ManagerDbContext _dbContext;
    public readonly ILogger<RemoveUserFromShopHandler> _logger;
    private readonly AuthUserService _authService;

    public RemoveUserFromShopHandler(IServiceProvider serviceProvider, ILogger<RemoveUserFromShopHandler> logger, AuthUserService authService)
    {
        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ManagerDbContext>()
                      ?? throw new InvalidOperationException("ManagerDbContext cannot be null");
        _logger = logger;
        _authService = authService;
    }

    public async Task<RemoveUserFromShopResponse> Handle(RemoveUserFromShopRequest request, CancellationToken cancellationToken)
    {
        var authUser = _authService.AuthUser;
        var curentUser = _dbContext.Users
            .Include(x => x.Shops!)
            .ThenInclude(s => s.Accesses!)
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

        var access = shop.Accesses?.FirstOrDefault(x => x.UserId == user.Id);
        if (access == null)
        {
            throw new UserNotFoundError("User not found");
        }

        _dbContext.Set<ShopAccess>().Remove(access);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new RemoveUserFromShopResponse(true);
    }
}
