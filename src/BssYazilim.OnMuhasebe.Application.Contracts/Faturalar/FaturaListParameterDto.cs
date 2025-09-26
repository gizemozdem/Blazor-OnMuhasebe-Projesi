using BssYazilim.OnMuhasebe.CommonDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace BssYazilim.OnMuhasebe.Faturalar
{
   public class FaturaListParameterDto: PagedResultRequestDto,IDurum,IEntityDto
    {
        public FaturaTuru FaturaTuru { get; set; }
        public Guid SubeId { get; set; }
        public Guid DonemId { get; set; }
        public bool Durum { get; set; }
    }
}
