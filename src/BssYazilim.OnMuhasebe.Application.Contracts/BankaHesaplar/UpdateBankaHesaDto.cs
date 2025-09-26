using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace BssYazilim.OnMuhasebe.BankaHesaplar
{
  public  class UpdateBankaHesaDto:IEntityDto
    {

        public string Kod { get; set; }
        public string Ad { get; set; }
        public BankaHesapTuru? HesapTuru { get; set; } 
        public string HesapNo { get; set; }
        public string IbanNo { get; set; }
        public Guid? BankSubeId { get; set; }
        public Guid? OzelKod1Id { get; set; }
        public Guid? OzelKod2Id { get; set; }
        public string Aciklama { get; set; }
        public bool Durum { get; set; }
    }
}
