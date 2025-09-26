using BssYazilim.OnMuhasebe.CommonDtos;
using BssYazilim.OnMuhasebe.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BssYazilim.OnMuhasebe.Subeler
{
   public interface ISubeAppService: ICrudAppService<SelectSubeDto,ListSubeDto,SubeListParametrerDto,CreateSubeDto,
       UpdateSubeDto,CodeParameterDto>
    {
    }
}
