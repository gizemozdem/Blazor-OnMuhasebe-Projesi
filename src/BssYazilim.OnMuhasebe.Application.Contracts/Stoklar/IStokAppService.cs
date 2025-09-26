using BssYazilim.OnMuhasebe.CommonDtos;
using BssYazilim.OnMuhasebe.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BssYazilim.OnMuhasebe.Stoklar
{
    public interface IStokAppService: ICrudAppService<SelectStokDto,ListStokDto,StokListParametreDto,CreateStokDto,UpdateStokDto,CodeParameterDto>
    {
    }
}
