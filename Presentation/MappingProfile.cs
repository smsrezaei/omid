using AutoMapper;
using Infrastructure.Shared.Dto.Message;
using Infrastructure.Shared.Dto.ECommerce;
using Infrastructure.Shared.Dto.Person;
using Presentation.ViewModel;

namespace Presentation;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<MessageRequestDto, MessageResponseDto>().ReverseMap();
        CreateMap<ECommerceUserRequestDto, ECommerceUserResponseDto>().ReverseMap();
        CreateMap<PersonRequestDto, PersonResponseDto>().ReverseMap();
    }
}
