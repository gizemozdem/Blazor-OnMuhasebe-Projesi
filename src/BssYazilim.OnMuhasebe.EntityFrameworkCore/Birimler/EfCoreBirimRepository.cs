using BssYazilim.OnMuhasebe.Commons;
using BssYazilim.OnMuhasebe.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.EntityFrameworkCore;

namespace BssYazilim.OnMuhasebe.Birimler
{
    public class EfCoreBirimRepository : EfCoreCommonRepository<Birim>,IBirimRepository
    {
        public EfCoreBirimRepository(IDbContextProvider<OnMuhasebeDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }
    }
}
