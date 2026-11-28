namespace OnlineStore.ManagerService.Api.Constants;

public class ServiceConstants
{
    public const string ServiceBane = "manager-service";
    public const string GraphQLPath = $"/api/{ServiceBane}/graphql";
    public const string GraphPrefix = "Manager";
    public const string CommonQueryType = $"{GraphPrefix}Query";
    public const string CommonMutationType = $"{GraphPrefix}Mutation";
}
