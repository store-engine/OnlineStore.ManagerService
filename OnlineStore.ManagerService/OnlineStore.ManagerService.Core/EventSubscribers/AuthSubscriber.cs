//using Events.UserModels;
//using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.CommonComponent.Kafka.Events.UserEvent;
using OnlineStore.ManagerService.DataAccess;
using OnlineStore.ManagerService.Models;
//using Silverback.Database;

namespace OnlineStore.ManagerService.Core.EventSubscribers;

public class AuthSubscriber
{
    private readonly ILogger<AuthSubscriber> _logger;
    private readonly ManagerDbContext _dbContext;

    public AuthSubscriber(ILogger<AuthSubscriber> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ManagerDbContext>();
    }

    public async void OnMessageReceived(EmailConfermedEvent message)
    {
        _logger.LogInformation($"Received EmailConfermedEvent for Email: {message.Email}");

        var user = _dbContext.Users.FirstOrDefault(x => x.Email == message.Email);
        _logger.LogInformation($"User lookup result: {(user != null ? "Found" : "Not Found")}");

        if (user == null)
        {
            var newUser = new User
            {
                Email = message.Email,
                Username = message.UserName,
                Id = message.UserId,
                Role = message.RoleName
            };

            await _dbContext.Users.AddAsync(newUser);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"New user created with Email: {newUser.Email}, Username: {newUser.Username}, Role: {newUser.Role}");
        }
    }

    public async void OnMessageReceived(UserRoleUpdatedEvent message)
    {
        _logger.LogInformation($"Received UserRoleUpdatedEvent for UserId: {message.UserId}, New Role: {message.RoleName}");

        var user = _dbContext.Users.FirstOrDefault(x => x.Id == message.UserId);
        _logger.LogInformation($"User lookup result: {(user != null ? "Found" : "Not Found")}");

        if (user != null)
        {
            user.Role = message.RoleName;
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"User role updated for UserId: {user.Id}, New Role: {user.Role}");
        }
    }
}
