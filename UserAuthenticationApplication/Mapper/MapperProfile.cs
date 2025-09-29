using AutoMapper;
using UserAuthenticationApplication.Dtos;
using UserAuthenticationDomain.Entities;


namespace UserAuthenticationApplication.Mapper;

public class MapperProfile : Profile 
{
    public MapperProfile()
    {
        CreateMap<UserDto, User>().ReverseMap();
    } 
}
