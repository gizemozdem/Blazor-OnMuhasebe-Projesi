using BssYazilim.OnMuhasebe.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;

namespace BssYazilim.OnMuhasebe.BankaSubeler
{
    public class BankaSubeManager: DomainService
    {
        private readonly IBankaSubeRepository _bankaSubeRepository;
        private readonly IBankaRepository _bankaRepository;
        private readonly IOzelKodRepository _ozelKodRepository;

        public BankaSubeManager(IBankaSubeRepository bankaSubeRepository, IBankaRepository bankaRepository, IOzelKodRepository ozelKodRepository)
        {
            _bankaSubeRepository = bankaSubeRepository;
            _bankaRepository = bankaRepository;
            _ozelKodRepository = ozelKodRepository;
        }
        public async Task CheckCreateAsync(string kod, Guid? bankaId,Guid? ozelKod1Id, Guid? ozelKod2Id)
        {
            await _bankaRepository.EntityAnyAsync(bankaId, x => x.Id == bankaId);
            await _bankaSubeRepository.KodAnyAsync(kod, x => x.Kod == kod && x.BankaId== bankaId);

            await _ozelKodRepository.EntityAnyAsync(ozelKod1Id, OzelKodTuru.OzelKod1, KartTuru.BankaSube);
            await _ozelKodRepository.EntityAnyAsync(ozelKod2Id, OzelKodTuru.OzelKod2, KartTuru.BankaSube);
        }
        public async Task CheckUpdateAsync(Guid id, string kod, BankaSube entity, Guid? ozelKod1Id, Guid? ozelKod2Id)

        {
            await _bankaSubeRepository.KodAnyAsync(kod, x => x.Id != id && x.Kod == kod && x.BankaId == entity.BankaId,
                entity.Kod != kod);

            await _ozelKodRepository.EntityAnyAsync(ozelKod1Id, OzelKodTuru.OzelKod1, KartTuru.BankaSube, entity.OzelKod1Id != ozelKod1Id);
            await _ozelKodRepository.EntityAnyAsync(ozelKod2Id, OzelKodTuru.OzelKod2, KartTuru.BankaSube, entity.OzelKod2Id != ozelKod2Id);
        }
        public async Task CheckDeleteAsync(Guid id)
        {
            await _bankaSubeRepository.RelationalEntityAnyAsnc(
                x => x.BankaHesaplar.Any(y => y.BankSubeId == id) ||
                x.MakbuzHareketler.Any(y => y.CekBankaSubeId == id));
        }


    }
}
