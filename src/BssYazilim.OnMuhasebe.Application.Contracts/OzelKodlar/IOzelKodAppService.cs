using BssYazilim.OnMuhasebe.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BssYazilim.OnMuhasebe.OzelKodlar
{
   public interface IOzelKodAppService: ICrudAppService<SelectOzelKodDto,ListOzelKodDto,OzelKodListParameterDto,CreateOzelKodDto,
       UpdateOzelKodDto,OzelKodCodeParameterDto>
    {
    }
}
