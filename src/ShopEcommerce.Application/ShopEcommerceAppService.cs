using ShopEcommerce.Localization;
using Volo.Abp.Application.Services;

namespace ShopEcommerce;

/* Inherit your application services from this class.
 */
public abstract class ShopEcommerceAppService : ApplicationService
{
    protected ShopEcommerceAppService()
    {
        LocalizationResource = typeof(ShopEcommerceResource);
    }
}
