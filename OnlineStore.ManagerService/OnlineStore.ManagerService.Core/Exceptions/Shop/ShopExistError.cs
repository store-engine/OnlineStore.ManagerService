using OnlineStore.CommonComponent.BaseTypes;

namespace OnlineStore.ManagerService.Core.Exceptions.Shop;

public class ShopExistError: BaseErrorException
{
    public ShopExistError(string message) : base(message)
    {
    }

    public override string ErrorCode => "SHOP_EXIST";
}
