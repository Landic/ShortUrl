using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ShortUrl.Application.DTOs.ShortUrls;
using ShortUrl.Domain.Entities;

namespace ShortUrl.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ShortUrls, ShortUrlDto>()
                .ForMember(dest => dest.CreatedBy,
                    opt => opt.MapFrom(src => src.CreatedBy.Name));
        }
    }
}
