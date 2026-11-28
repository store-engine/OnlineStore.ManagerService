using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.CommonComponent.Auth;
using OnlineStore.ManagerService.Core.Exceptions.User;
using OnlineStore.ManagerService.DataAccess;

namespace OnlineStore.ManagerService.Core.Handlers.GetAllShops;

public class GetAllShopsHandler : IRequestHandler<GetAllShopsRequest, IQueryable<GetAllShopsResponse>>
{
    private readonly ManagerDbContext _dbContext;
    private readonly ILogger<GetAllShopsHandler> _logger;
    private readonly AuthUserService _authService;

    public GetAllShopsHandler(IServiceProvider serviceProvider, ILogger<GetAllShopsHandler> logger, AuthUserService authService)
    {
        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ManagerDbContext>()
                      ?? throw new InvalidOperationException("ManagerDbContext cannot be null");
        _logger = logger;
        _authService = authService;
    }

    public Task<IQueryable<GetAllShopsResponse>> Handle(GetAllShopsRequest request, CancellationToken cancellationToken)
    {
        var authUser = _authService.AuthUser;
        var user = _dbContext.Users.SingleOrDefault(x => x.Id == authUser.UserId && x.Email == authUser.Email);

        if (user == null)
        {
            throw new UserNotFoundError("User not found");
        }

        var myShops = _dbContext.Shops.Where(x => x.OwnerId == user.Id && x.IsDeleted == false).Select(x => new GetAllShopsResponse
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            IsDeleted = x.IsDeleted,
            IsPublic = x.IsPublic,
            OwnerEmail = user.Email,
            IsOwner = true
        });

        var sharedShops = _dbContext.Shops
            .Where(x => 
                x.Accesses.Any(x => x.UserId == user.Id) && 
                x.IsDeleted == false)
            .Select(x => new GetAllShopsResponse
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                IsDeleted = x.IsDeleted,
                IsPublic = x.IsPublic,
                OwnerEmail = x.Owner.Email,
                IsOwner = false
            });

        return Task.FromResult(myShops.Concat(sharedShops));
    }
}
