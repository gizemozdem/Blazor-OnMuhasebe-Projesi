using BssYazilim.OnMuhasebe.CommonDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace BssYazilim.OnMuhasebe.Makbuzlar
{
  public  class MakbuzListParameterDto:PagedResultRequestDto,IDurum,IEntityDto
    {
        public MakbuzTuru MakbuzTuru { get; set; }
        public Guid SubeId { get; set; }
        public Guid DonemId { get; set; }
        public bool Durum { get; set; }
    }
}
