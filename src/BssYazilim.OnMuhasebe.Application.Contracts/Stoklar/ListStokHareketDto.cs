using BssYazilim.OnMuhasebe.FaturaHareketler;
using BssYazilim.OnMuhasebe.Faturalar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace BssYazilim.OnMuhasebe.Stoklar
{
   public class ListStokHareketDto: EntityDto<Guid>
    {
        public Guid? StokId { get; set; }
        public Guid? FaturaId { get; set; }
        public DateTime Tarih { get; set; }
        public string BelgeNo { get; set; }
        public FaturaTuru FaturaTuru { get; set; }
        public string BelgeTuru { get; set; }
        public FaturaHareketTuru HareketTuru { get; set; }
        public string HareketTuruAdi { get; set; }
        public string Aciklama { get; set; }
        public decimal Miktar { get; set; }
        public string Birim { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal Tutar { get; set; }
    }
}
