using BssYazilim.OnMuhasebe.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BssYazilim.OnMuhasebe.Makbuzlar
{
    public interface IMakbuzAppService: ICrudAppService<SelectMakbuzDto,ListMakbuzDto,MakbuzListParameterDto,
        CreateMakbuzDto,UpdateMakbuzDto,MakbuzNoParameterDto>
    {
    }
}
