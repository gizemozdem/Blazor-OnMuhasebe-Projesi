using BssYazilim.OnMuhasebe.CommonDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace BssYazilim.OnMuhasebe.OzelKodlar
{
   public class OzelKodListParameterDto:PagedResultRequestDto,IDurum,IEntityDto
    {
        public OzelKodTuru KodTuru { get; set; }
        public KartTuru KartTuru { get; set; }
        public bool Durum { get; set; }
    }
}
