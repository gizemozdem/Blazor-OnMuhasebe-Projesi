using BssYazilim.OnMuhasebe.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BssYazilim.OnMuhasebe.BankaHesaplar
{
    public interface IBankaHesapAppService:ICrudAppService<SelectBankaHesapDto,ListBankaHesapDto,
        BankaHesapListParameterDto,CreateBankaHesapDto,UpdateBankaHesaDto,BankaHesapCodeParameterDto>
    {
    }
}
