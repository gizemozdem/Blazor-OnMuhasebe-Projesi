using BssYazilim.OnMuhasebe.CommonDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace BssYazilim.OnMuhasebe.BankaSubeler
{
   public class BankaSubeListParameterDto: PagedResultRequestDto,IDurum,IEntityDto
    {
        public Guid BankaId { get; set; }
        public bool Durum { get; set; }
    }
}
