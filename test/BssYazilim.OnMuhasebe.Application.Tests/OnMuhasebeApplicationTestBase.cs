using Volo.Abp.Modularity;

namespace BssYazilim.OnMuhasebe;

public abstract class OnMuhasebeApplicationTestBase<TStartupModule> : OnMuhasebeTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
