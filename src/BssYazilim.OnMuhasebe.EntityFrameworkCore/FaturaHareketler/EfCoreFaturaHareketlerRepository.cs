using BssYazilim.OnMuhasebe.Commons;
using BssYazilim.OnMuhasebe.EntityFrameworkCore;
using BssYazilim.OnMuhasebe.Faturalar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.EntityFrameworkCore;

namespace BssYazilim.OnMuhasebe.FaturaHareketler
{
    public class EfCoreFaturaHareketlerRepository : EfCoreCommonRepository<FaturaHareket>, IFaturaHareketRepository
    {
        public EfCoreFaturaHareketlerRepository(IDbContextProvider<OnMuhasebeDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }
    }
}
