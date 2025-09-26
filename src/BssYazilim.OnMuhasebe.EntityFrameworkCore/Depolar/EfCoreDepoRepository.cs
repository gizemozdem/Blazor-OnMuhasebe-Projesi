using BssYazilim.OnMuhasebe.Commons;
using BssYazilim.OnMuhasebe.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.EntityFrameworkCore;

namespace BssYazilim.OnMuhasebe.Depolar
{
    public class EfCoreDepoRepository : EfCoreCommonRepository<Depo>,IDepoRepository
    {
        public EfCoreDepoRepository(IDbContextProvider<OnMuhasebeDbContext> dbContextProvider) 
            : base(dbContextProvider)
        {
        }
    }
}
