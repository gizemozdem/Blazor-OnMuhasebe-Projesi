using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace BssYazilim.OnMuhasebe.BankaSubeler
{
   public class CreateBankaSubeDto: IEntityDto
    {
        public string Kod { get; set; }
        public string Ad { get; set; }
        public Guid? BankaId { get; set; }
        public Guid? OzelKod1Id { get; set; }
        public Guid? OzelKod2Id { get; set; }
        public string Aciklama { get; set; }
        public bool Durum { get; set; }
    }
}
