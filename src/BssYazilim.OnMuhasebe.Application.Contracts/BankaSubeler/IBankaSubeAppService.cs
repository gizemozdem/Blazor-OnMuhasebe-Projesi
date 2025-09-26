using BssYazilim.OnMuhasebe.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BssYazilim.OnMuhasebe.BankaSubeler
{
   public interface IBankaSubeAppService: ICrudAppService<SelectBankaSubeDto,ListBankaSubeDto,
       BankaSubeListParameterDto,CreateBankaSubeDto,UpdateBankaSubeDto,BankaSubeCodeParameterDto>
    {
    }
}
