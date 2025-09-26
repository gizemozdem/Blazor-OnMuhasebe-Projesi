using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace BssYazilim.OnMuhasebe.Parametreler
{
  public  class SelectFirmaParametreDto: EntityDto<Guid>
    {
        public Guid SubeId { get; set; }
        public string SubeAdi { get; set; }
        public Guid DonemId { get; set; }
        public string DonemAdi { get; set; }
        public Guid? DepoId { get; set; }
        public string DepoAdi { get; set; }
    }
}
