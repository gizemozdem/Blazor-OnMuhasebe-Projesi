using AutoMapper;
using BssYazilim.OnMuhasebe.BankaHesaplar;
using BssYazilim.OnMuhasebe.Bankalar;
using BssYazilim.OnMuhasebe.BankaSubeler;

namespace BssYazilim.OnMuhasebe;

public class OnMuhasebeApplicationAutoMapperProfile : Profile
{
    public OnMuhasebeApplicationAutoMapperProfile()
    {
        //BANKA
        CreateMap<Banka, SelectBankaDto>()
            .ForMember(x => x.OzelKod1Adi, y => y.MapFrom(z => z.OzelKod1.Ad))
            .ForMember(x => x.OzelKod2Adi, y => y.MapFrom(z => z.OzelKod2.Ad));

        CreateMap<Banka, ListBankaDto>()
         .ForMember(x => x.OzelKod1Adi, y => y.MapFrom(z => z.OzelKod1.Ad))
            .ForMember(x => x.OzelKod2Adi, y => y.MapFrom(z => z.OzelKod2.Ad));
        CreateMap<CreateBankaDto, Banka>();
        CreateMap<UpdateBankaDto, Banka>();

        //BANKASUBE
        CreateMap<BankaSube, SelectBankaSubeDto>()
            .ForMember(x=>x.BankaAdi,y=>y.MapFrom(z=>z.Banka.Ad))
           .ForMember(x => x.OzelKod1Adi, y => y.MapFrom(z => z.OzelKod1.Ad))
           .ForMember(x => x.OzelKod2Adi, y => y.MapFrom(z => z.OzelKod2.Ad));

        CreateMap<BankaSube, ListBankaSubeDto>()
         .ForMember(x => x.BankaAdi, y => y.MapFrom(z => z.Banka.Ad))
         .ForMember(x => x.OzelKod1Adi, y => y.MapFrom(z => z.OzelKod1.Ad))
          .ForMember(x => x.OzelKod2Adi, y => y.MapFrom(z => z.OzelKod2.Ad));
        CreateMap<CreateBankaSubeDto, BankaSube>();
        CreateMap<UpdateBankaSubeDto, BankaSube>();

        //banka hesap
        CreateMap<BankaHesap, SelectBankaHesapDto>()
         .ForMember(x => x.BankaId, y => y.MapFrom(z => z.BankaSube.Banka.Id))

           .ForMember(x => x.BankaAdi, y => y.MapFrom(z => z.BankaSube.Ad))
         .ForMember(x => x.BankaSubeAdi, y => y.MapFrom(z => z.BankaSube.Ad))
         .ForMember(x => x.OzelKod1Adi, y => y.MapFrom(z => z.OzelKod1.Ad))
          .ForMember(x => x.OzelKod2Adi, y => y.MapFrom(z => z.OzelKod2.Ad));
        CreateMap<BankaHesap, ListBankaHesapDto>()
          .ForMember(x => x.BankaAdi, y => y.MapFrom(z => z.BankaSube.Ad))
         .ForMember(x => x.BankaSubeAdi, y => y.MapFrom(z => z.BankaSube.Ad))
         .ForMember(x => x.OzelKod1Adi, y => y.MapFrom(z => z.OzelKod1.Ad))
          .ForMember(x => x.OzelKod2Adi, y => y.MapFrom(z => z.OzelKod2.Ad));
        CreateMap<CreateBankaHesapDto, BankaHesap>();
        CreateMap<UpdateBankaHesaDto, BankaHesap>();

    }
}
