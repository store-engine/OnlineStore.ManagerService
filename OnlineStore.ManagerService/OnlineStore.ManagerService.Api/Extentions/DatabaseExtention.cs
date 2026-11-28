using Microsoft.EntityFrameworkCore;
using OnlineStore.ManagerService.DataAccess;

namespace OnlineStore.ManagerService.Api.Extentions;

public static class DatabaseExtention
{
    public static void SetDBConfigs(this WebApplicationBuilder builder)
    {
        var postgressConnString = Environment.GetEnvironmentVariable("ConnectionString");
        var connectionEnvVar = Environment.GetEnvironmentVariable("CONNECTION_STRING");
        if (string.IsNullOrEmpty(postgressConnString))
        {
            if (!string.IsNullOrEmpty(connectionEnvVar))
            {
                postgressConnString = connectionEnvVar;
            }
            else
            {
                postgressConnString = builder.Configuration.GetConnectionString("ConnectionString");
            }
        }

        builder.Services.AddDbContext<ManagerDbContext>(options => options.UseNpgsql(postgressConnString));
        //builder.Services.AddDbContext<ManagerDbContext>(options => options.UseSqlServer(connectionEnvVar));
    }
}
