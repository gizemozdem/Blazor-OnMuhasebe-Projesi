using BssYazilim.OnMuhasebe.CommonDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace BssYazilim.OnMuhasebe.Birimler
{
   public class BirimListParameterDto:PagedResultRequestDto,IDurum,IEntityDto
    {
        public bool Durum { get; set; }
    }
}
