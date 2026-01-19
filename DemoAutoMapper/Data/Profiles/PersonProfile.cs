using AutoMapper;
using DemoAutoMapper.Data.DTO;
using DemoAutoMapper.Data.Entities;

namespace DemoAutoMapper.Data.Profiles
{
    public class PersonProfile : Profile
    {
        public PersonProfile()
        {
             CreateMap<Person, PersonDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PersonId))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.PersonName)) 
                .ForMember(dest => dest.Mail, opt => opt.MapFrom(src => src.Email));  
        }
    }
}
