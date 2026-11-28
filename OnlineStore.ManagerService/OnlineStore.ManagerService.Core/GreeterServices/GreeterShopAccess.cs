using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.CommonComponent.Grpc.Contracts.ShopAccess;
using OnlineStore.ManagerService.DataAccess;
using ProtoBuf.Grpc;

namespace OnlineStore.ManagerService.Core.GreeterServices;

public class GreeterShopAccess : IGreeterShopAccess
{
    private readonly ILogger<GreeterShopAccess> _logger;
    private readonly ManagerDbContext _dbContext;

    public GreeterShopAccess(ILogger<GreeterShopAccess> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ManagerDbContext>();
    }

    public Task<ShopAccessResponse> GetAccessAsync(ShopAccessRequest request, CallContext context = default)
    {
        if (!IsRequestValid(request))
        {
            return Task.FromResult(new ShopAccessResponse { IsAccessAllowed = false });
        }

        var shopsResponse = new List<bool>();

        if (request.Shops.Count > 0)
        {
            foreach (var shopName in request.Shops)
            {
                var result = CheckAccess(shopName, request.UserId);
                if (!result)
                {
                    return Task.FromResult(new ShopAccessResponse { IsAccessAllowed = false });
                }
                shopsResponse.Add(result);
            }
        }

        if (shopsResponse.Where(x => x == true).Count() == request.Shops.Count)
        {
            return Task.FromResult(new ShopAccessResponse { IsAccessAllowed = true });
        }

        return Task.FromResult(new ShopAccessResponse { IsAccessAllowed = false });
    }

    private bool CheckAccess(string shopName, Guid userId)
    {
        var shop = _dbContext.Shops.Include(x => x.Accesses).FirstOrDefault(x => x.Name == shopName);
        if (shop == null)
        {
            return false;
        }

        if (shop.OwnerId == userId)
        {
            return true;
        }

        var access = shop.Accesses.FirstOrDefault(x => x.UserId == userId);
        if (access != null)
        {
            return true;
        }

        return false;
    }

    private bool IsRequestValid(ShopAccessRequest request)
    {
        if (request.Shops.Count == 0)
        {
            _logger.LogError("Shops are required.");
            return false;
        }

        if (request.UserId == Guid.Empty)
        {
            _logger.LogError("UserId is required");
            return false;
        }

        return true;
    }
}
