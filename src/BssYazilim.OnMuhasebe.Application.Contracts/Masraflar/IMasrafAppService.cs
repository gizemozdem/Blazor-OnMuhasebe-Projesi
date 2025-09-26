using BssYazilim.OnMuhasebe.CommonDtos;
using BssYazilim.OnMuhasebe.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BssYazilim.OnMuhasebe.Masraflar
{
   public interface IMasrafAppService: ICrudAppService<SelectMasrafDto,ListMasrafDto,MasrafListParametreDto,
       CreateMasrafDto,UpdateMasrafDto,CodeParameterDto>
    {
    }
}
