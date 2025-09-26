using BssYazilim.OnMuhasebe.CommonDtos;
using BssYazilim.OnMuhasebe.Faturalar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace BssYazilim.OnMuhasebe.Stoklar
{
   public class StokHareketListParametreDto:PagedResultRequestDto,IDurum,IEntityDto
    {
        public FaturaHareketTuru? HareketTuru { get; set; }
        public Guid EntityId { get; set; }
        public Guid SubeId { get; set; }
        public Guid DonemId { get; set; }
        public bool Durum { get; set; }
    }
}
