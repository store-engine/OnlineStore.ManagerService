using OnlineStore.CommonComponent.BaseTypes;

namespace OnlineStore.ManagerService.Core.Exceptions.Shop;

public class UserIsOwnerError: BaseErrorException
{
    public UserIsOwnerError(string message) : base(message)
    {
    }

    public override string ErrorCode => "USER_IS_OWNER";
}
