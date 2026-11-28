using MediatR;
using OnlineStore.ManagerService.Core.Handlers.GetShops;
using OnlineStore.ManagerService.Core.Mediatr;
using System.Reflection;

namespace OnlineStore.ManagerService.Api.Extentions;

public static class MediatRConfigurator
{
    public static void SetMediatR(this WebApplicationBuilder builder)
    {
        builder.Services.AddMediatR(x => x.RegisterServicesFromAssembly(typeof(ShopResponse).GetTypeInfo().Assembly));
        builder.Services.AddSingleton<IMediator, Mediator>();
        builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(GenericPipelineBehavior<,>));
    }
}