using OnlineStore.CommonComponent.BaseTypes;

namespace OnlineStore.ManagerService.Core.Exceptions.Shop;

public class UserAlreadyAddedError: BaseErrorException
{
    public UserAlreadyAddedError(string message) : base(message)
    {
    }

    public override string ErrorCode => "USER_ALREADY_ADDED";
}
