using BssYazilim.OnMuhasebe.Localization;
using Volo.Abp.AspNetCore.Components;

namespace BssYazilim.OnMuhasebe.Blazor;

public abstract class OnMuhasebeComponentBase : AbpComponentBase
{
    protected OnMuhasebeComponentBase()
    {
        LocalizationResource = typeof(OnMuhasebeResource);
    }
}
