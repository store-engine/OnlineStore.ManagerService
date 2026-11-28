using OnlineStore.CommonComponent.BaseTypes;

namespace OnlineStore.ManagerService.Core.Exceptions.User;

public class UserNotFoundError: BaseErrorException
{
    public UserNotFoundError(string message) : base(message)
    {
    }

    public override string ErrorCode => "USER_NOT_FOUND";
}
