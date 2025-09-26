using System.Threading.Tasks;

namespace BssYazilim.OnMuhasebe.Data;

public interface IOnMuhasebeDbSchemaMigrator
{
    Task MigrateAsync();
}
