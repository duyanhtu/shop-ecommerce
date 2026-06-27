using Microsoft.Extensions.Localization;
using ShopEcommerce.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace ShopEcommerce;

[Dependency(ReplaceServices = true)]
public class ShopEcommerceBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<ShopEcommerceResource> _localizer;

    public ShopEcommerceBrandingProvider(IStringLocalizer<ShopEcommerceResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
