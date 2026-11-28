using OnlineStore.ManagerService.Api.Constants;
using OnlineStore.ManagerService.Api.Errors;
using OnlineStore.ManagerService.Api.Schemas.Mutations;
using OnlineStore.ManagerService.Api.Schemas.Queries;

namespace OnlineStore.ManagerService.Api.Extentions;

public static class GraphQLServiceExtention
{
    public static void SetGraphQL(this WebApplicationBuilder builder)
    {
        builder.Services
            .AddGraphQLServer()
            .AddQueryType(q => q.Name(ServiceConstants.CommonQueryType))
                .AddTypeExtension<ShopQuery>()
                //.AddTypeExtension<AccessQuery>()
            .AddMutationType(q => q.Name(ServiceConstants.CommonMutationType))
                .AddTypeExtension<ShopMutation>()
            .AddFiltering()
            .AddSorting()
            .AddProjections()
            .AddAuthorization()
            .AddInMemorySubscriptions()
            .AddErrorFilter<GraphQLErrorFilter>();
    }
}
