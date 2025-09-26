using BssYazilim.OnMuhasebe.CommonDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace BssYazilim.OnMuhasebe.BankaHesaplar
{
  public  class BankaHesapListParameterDto:PagedResultRequestDto,IEntityDto,IDurum
    {
        public BankaHesapTuru? HesapTuru { get; set; }
        public Guid SubeId { get; set; }
        public bool Durum { get; set; }
    }
}
