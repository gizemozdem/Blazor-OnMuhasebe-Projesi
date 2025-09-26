using BssYazilim.OnMuhasebe.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BssYazilim.OnMuhasebe.Parametreler
{
    public interface IFirmaParametreAppService: ICrudAppService<SelectFirmaParametreDto,SelectFirmaParametreDto,
        FirmaParametreListParameterDto,CreateFirmaParametreDto,UpdateFirmaParametreDto>
    {
    }
}
