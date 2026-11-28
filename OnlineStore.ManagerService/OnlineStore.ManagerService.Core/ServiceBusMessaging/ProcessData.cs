using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using OnlineStore.CommonComponent.Kafka.Events.UserEvent;
using OnlineStore.ManagerService.Core.Abstractions;
using OnlineStore.ManagerService.DataAccess;
using OnlineStore.ManagerService.Models;

namespace OnlineStore.ManagerService.Core.ServiceBusMessaging;

public class ProcessData : IProcessData
{
    private readonly Dictionary<string, Action<string>> payloadActions;
    private readonly ILogger<ProcessData> _logger;
    private readonly ManagerDbContext _dbContext;

    public ProcessData(ILogger<ProcessData> logger, IServiceProvider serviceProvider)
    {
        payloadActions = new Dictionary<string, Action<string>>
        {
            { nameof(EmailConfermedEvent), (string json) => OnMessageReceived(JsonConvert.DeserializeObject<EmailConfermedEvent>(json)) },
            { nameof(UserRoleUpdatedEvent), (string json) => OnMessageReceived(JsonConvert.DeserializeObject<UserRoleUpdatedEvent>(json)) }
        };

        _logger = logger;
        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ManagerDbContext>();
    }

    public void Handle(string jsonPayload, string typeName)
    {
        if (payloadActions.ContainsKey(typeName))
        {
            payloadActions[typeName](jsonPayload);
        }
    }

    private void OnMessageReceived(EmailConfermedEvent message)
    {
        var user = _dbContext.Users.SingleOrDefault(x => x.Email == message.Email);
        if (user == null)
        {
            var newUser = new User
            {
                Email = message.Email,
                Username = message.UserName,
                Id = message.UserId,
                Role = message.RoleName
            };

            _dbContext.Users.Add(newUser);
            _dbContext.SaveChanges();
        }
    }

    private void OnMessageReceived(UserRoleUpdatedEvent message)
    {
        var user = _dbContext.Users.SingleOrDefault(x => x.Id == message.UserId);
        if (user != null)
        {
            user.Role = message.RoleName;
            _dbContext.SaveChanges();
        }
    }
}