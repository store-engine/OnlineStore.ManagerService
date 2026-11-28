using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ManagerService.DataAccess;

namespace OnlineStore.ManagerService.Core.Handlers.GetShops;

public class GetShopsHandler : IRequestHandler<GetShopsQuery, IEnumerable<ShopResponse>>
{
    private readonly ManagerDbContext _dbContext;
    private readonly ILogger<GetShopsHandler> _logger;

    public GetShopsHandler(IServiceProvider serviceProvider, ILogger<GetShopsHandler> logger)
    {
        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ManagerDbContext>();
        _logger = logger;
    }

    public Task<IEnumerable<ShopResponse>> Handle(GetShopsQuery request, CancellationToken cancellationToken)
    {
        var shops = _dbContext.Shops
            .Where(x => x.IsDeleted == false && x.IsPublic == true)
            .Select(x => new ShopResponse
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description
            })
            .AsEnumerable();

        return Task.FromResult(shops);
    }
}
