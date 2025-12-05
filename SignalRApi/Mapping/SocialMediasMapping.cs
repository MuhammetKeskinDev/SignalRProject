using AutoMapper;
using SignalRDtoLayer.SocialMediasDtos;
using SignalREntityLayer.Entities;

namespace SignalRApi.Mapping
{
    public class SocialMediasMapping : Profile
    {
        public SocialMediasMapping()
        {
            CreateMap<SocialMedia,ResultSocialMediasDto>().ReverseMap();
            CreateMap<SocialMedia,CreateSocialMediasDto>().ReverseMap();
            CreateMap<SocialMedia,UpdateSocialMediasDto>().ReverseMap();
            CreateMap<SocialMedia,GetSocialMediasDto>().ReverseMap();
        }
    }
}
