using BssYazilim.OnMuhasebe.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BssYazilim.OnMuhasebe.Kasalar
{
    public interface IKasaAppService: ICrudAppService<SelectKasaDto,ListKasaDto,KasaListParameterDto,CreateKasaDto,
        UpdateKasaDto,KasaCodeParameterDto>
    {
    }
}
