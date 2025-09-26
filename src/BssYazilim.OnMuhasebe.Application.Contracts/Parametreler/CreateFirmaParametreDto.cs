using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace BssYazilim.OnMuhasebe.Parametreler
{
   public class CreateFirmaParametreDto: IEntityDto
    {
        public Guid UserId { get; set; }
        public Guid SubeId { get; set; }
        public Guid DonemId { get; set; }
        public Guid? DepoId { get; set; }

    }
}
