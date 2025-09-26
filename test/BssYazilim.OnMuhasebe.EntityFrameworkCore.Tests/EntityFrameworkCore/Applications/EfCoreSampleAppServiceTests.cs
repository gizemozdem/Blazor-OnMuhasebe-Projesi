using BssYazilim.OnMuhasebe.Samples;
using Xunit;

namespace BssYazilim.OnMuhasebe.EntityFrameworkCore.Applications;

[Collection(OnMuhasebeTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<OnMuhasebeEntityFrameworkCoreTestModule>
{

}
