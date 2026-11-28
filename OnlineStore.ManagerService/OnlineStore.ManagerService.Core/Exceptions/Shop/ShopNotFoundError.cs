using OnlineStore.CommonComponent.BaseTypes;

namespace OnlineStore.ManagerService.Core.Exceptions.Shop;

public class ShopNotFoundError: BaseErrorException
{
    public ShopNotFoundError(string message) : base(message)
    {
    }

    public override string ErrorCode => "SHOP_NOT_FOUND";
}
