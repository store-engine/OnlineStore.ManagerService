using OnlineStore.CommonComponent.BaseTypes;

namespace OnlineStore.ManagerService.Api.Errors;

public class GraphQLErrorFilter : IErrorFilter
{
    public IError OnError(IError error)
    {
        if (error.Exception != null)
        {
            var exception = error.Exception as BaseErrorException;
            var message = exception?.Message ?? error.Exception.Message;
            return ErrorBuilder.New()
                .SetMessage(message)
                .SetCode(exception?.ErrorCode)
                .Build();
        }
        else
        {
            return error;
        }
    }
}
