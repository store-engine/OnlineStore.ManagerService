using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.CommonComponent.Auth;
using OnlineStore.ManagerService.Core.Exceptions.Shop;
using OnlineStore.ManagerService.Core.Exceptions.User;
using OnlineStore.ManagerService.DataAccess;

namespace OnlineStore.ManagerService.Core.Handlers.GetAllUsersInShop;

public class GetAllUsersInShopHandler: IRequestHandler<GetAllUsersInShopRequest, IQueryable<GetAllUsersInShopResponse>>
{
    public readonly ManagerDbContext _dbContext;
    public readonly ILogger<GetAllUsersInShopHandler> _logger;
    public readonly AuthUserService _authService;

    public GetAllUsersInShopHandler(IServiceProvider serviceProvider, ILogger<GetAllUsersInShopHandler> logger, AuthUserService authService)
    {
        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ManagerDbContext>()
                      ?? throw new InvalidOperationException("ManagerDbContext cannot be null");
        _logger = logger;
        _authService = authService;
    }

    public async Task<IQueryable<GetAllUsersInShopResponse>> Handle(GetAllUsersInShopRequest request, CancellationToken cancellationToken)
    {
        var authUser = _authService.AuthUser;
        var curentUser = await _dbContext.Users
            .Include(x => x.Shops!)
            .ThenInclude(s => s.Accesses!)
            .ThenInclude(a => a.User)
            .SingleOrDefaultAsync(x => x.Id == authUser.UserId && x.Email == authUser.Email, cancellationToken);

        if (curentUser == null)
        {
            throw new UserNotFoundError("User not found");
        }

        var shop = curentUser.Shops?.SingleOrDefault(x => x.Name == request.ShopName);
        if (shop == null)
        {
            throw new ShopNotFoundError("Shop not found");
        }

        var users = shop.Accesses?
                        .Select(x => new GetAllUsersInShopResponse(x.User!.Email))
                        .AsQueryable();

        return users;
    }
}
