using BssYazilim.OnMuhasebe.CommonDtos;
using BssYazilim.OnMuhasebe.Makbuzlar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace BssYazilim.OnMuhasebe.MakbuzHareketler
{
    public class MakbuzHareketListParameterDto: PagedResultRequestDto,IDurum,IEntityDto
    {
        public Guid EntityId { get; set; }
        public OdemeTuru OdemeTuru { get; set; }
        public Guid SubeId { get; set; }
        public Guid DonemId { get; set; }
        public bool Durum { get; set; }
    }
}
