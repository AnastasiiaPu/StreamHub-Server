using AutoMapper;
using StreamHub.Application.DTOs.Category;
using StreamHub.Application.DTOs.Channel;
using StreamHub.Domain.Entities;

namespace StreamHub.Application.Common.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Category, CategoryDto>();
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>();

            CreateMap<Channel, ChannelDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty));
            CreateMap<CreateChannelDto, Channel>();
            CreateMap<UpdateChannelDto, Channel>();
        }
    }
}
