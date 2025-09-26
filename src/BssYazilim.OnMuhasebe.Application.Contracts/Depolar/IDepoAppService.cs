using BssYazilim.OnMuhasebe.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BssYazilim.OnMuhasebe.Depolar
{
  public  interface IDepoAppService: ICrudAppService<SelectDepoDto,ListDepoDto,DepoListParameterDto,
      CreateDepoDto,UpdateDepoDto,DepoCodeParameterDto>
    {
    }
}
