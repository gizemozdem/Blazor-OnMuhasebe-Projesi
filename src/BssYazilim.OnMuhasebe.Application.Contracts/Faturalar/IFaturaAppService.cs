using BssYazilim.OnMuhasebe.FaturaHareketler;
using BssYazilim.OnMuhasebe.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BssYazilim.OnMuhasebe.Faturalar
{
    public interface IFaturaAppService: ICrudAppService<SelectFaturaHareketDto,ListFaturaDto,FaturaListParameterDto,
        CreateFaturaDto,UpdateFaturaDto,FaturaNoParameterDto>
    {
    }
}
