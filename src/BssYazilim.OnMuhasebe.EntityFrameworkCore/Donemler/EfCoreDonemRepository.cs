using BssYazilim.OnMuhasebe.Commons;
using BssYazilim.OnMuhasebe.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.EntityFrameworkCore;

namespace BssYazilim.OnMuhasebe.Donemler
{
    public class EfCoreDonemRepository : EfCoreCommonRepository<Donem>,IDonemRepository
    {
        public EfCoreDonemRepository(IDbContextProvider<OnMuhasebeDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }
    }
}
