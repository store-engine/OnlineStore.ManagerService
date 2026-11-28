using OnlineStore.CommonComponent.BaseTypes;

namespace OnlineStore.ManagerService.Core.Exceptions.Shop;

internal class ShopCreateError: BaseErrorException
{
    public ShopCreateError(string message) : base(message)
    {
    }

    public override string ErrorCode => "SHOP_NOT_CREATED";
}
