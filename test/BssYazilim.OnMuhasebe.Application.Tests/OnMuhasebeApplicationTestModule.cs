using Volo.Abp.Modularity;

namespace BssYazilim.OnMuhasebe;

[DependsOn(
    typeof(OnMuhasebeApplicationModule),
    typeof(OnMuhasebeDomainTestModule)
)]
public class OnMuhasebeApplicationTestModule : AbpModule
{

}
