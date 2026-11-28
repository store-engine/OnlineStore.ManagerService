using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.FeatureManagement;
using OnlineStore.CommonComponent.Auth;
using OnlineStore.ManagerService.Api.Constants;
using OnlineStore.ManagerService.Api.Extentions;
using OnlineStore.ManagerService.Core.Abstractions;
using OnlineStore.ManagerService.Core.GreeterServices;
using OnlineStore.ManagerService.Core.ServiceBusMessaging;
using OnlineStore.ManagerService.Core.Services;
using OnlineStore.ManagerService.DataAccess;
using ProtoBuf.Grpc.Server;

namespace OnlineStore.ManagerService.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddFeatureManagement(builder.Configuration.GetSection("FeatureFlags"));

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: MyAllowSpecificOrigins,
                                  builder =>
                                  {
                                      var origins = Environment.GetEnvironmentVariable("CORS_ORIGINS")?.Split(';');
                                      builder.WithOrigins(origins)
                                            .AllowAnyHeader()
                                            .AllowAnyMethod();
                                  });
            });

            builder.SetGraphQL();
            builder.SetAuthentication();
            builder.SetMediatR();
            builder.Services.AddFluentValidationAutoValidation();

            builder.SetDBConfigs();
            builder.AddKafkaService();

            builder.Services.AddCodeFirstGrpc();

            builder.Services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            builder.Services.AddTransient<AuthUserService>();
            builder.Services.AddTransient<IProduserServiceWrapper, ProduserServiceWrapper>();
            builder.Services.AddTransient<IProcessData, ProcessData>();

            var app = builder.Build();

            app.UseCors(MyAllowSpecificOrigins);
            app.UseAuthentication();
            app.UseWebSockets();

            if (app.Environment.IsDevelopment())
            {
                app.MapGraphQL(ServiceConstants.GraphQLPath);
            }
            else
            {
                app.MapGraphQL("/");
            }

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ManagerDbContext>();
                db.Database.Migrate();
            }

            //grpc
            app.MapGrpcService<GreeterShopAccess>();
            app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");
            /////
            ///
            
            
            app.Run();
        }
    }
}
