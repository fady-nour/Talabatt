using AutoMapper;
using Domain.Entities.ProductModule;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfile
{
    public class ProductProfile:Profile
    {
        public ProductProfile() 
        {
            CreateMap<ProductBrand,BrandResultDto>();
            CreateMap<ProductType,TypeResultDto>();
            CreateMap<Product, ProductResultDto>()
                .ForMember(dest => dest.BrandName, options => options.MapFrom(src => src.ProductBrand.Name)).
                ForMember(dest => dest.TypeName, options => options.MapFrom(src => src.ProductType.Name)).
                ForMember(dest=>dest.PictureUrl,options=>options.MapFrom<PictureUrlResolver>());
        
        
        }
    }
}
