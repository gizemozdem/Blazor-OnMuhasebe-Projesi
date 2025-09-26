using BssYazilim.OnMuhasebe.Commons;
using BssYazilim.OnMuhasebe.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.EntityFrameworkCore;

namespace BssYazilim.OnMuhasebe.Bankalar
{
    public class EfCoreBankaRepository : EfCoreCommonRepository<Banka>,IBankaRepository
    {
        public EfCoreBankaRepository(IDbContextProvider<OnMuhasebeDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }
    }
}
