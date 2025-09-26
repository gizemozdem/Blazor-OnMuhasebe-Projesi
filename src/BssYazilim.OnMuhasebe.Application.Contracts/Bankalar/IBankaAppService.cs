using BssYazilim.OnMuhasebe.CommonDtos;
using BssYazilim.OnMuhasebe.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BssYazilim.OnMuhasebe.Bankalar
{
    public interface IBankaAppService:ICrudAppService<SelectBankaDto,ListBankaDto,BankaListParameterDto,CreateBankaDto,
        UpdateBankaDto,CodeParameterDto>
    {
    }
}
