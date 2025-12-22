using AutoMapper;
using E_Commerce.Web.DomainLayer.Models;
using Shared.DataTransferObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.MappingProfiles
{
    public class ProductProfile:Profile
    {
        public ProductProfile()
        {
            CreateMap<Product,ProductDto>()
                .ForMember(Dist=>Dist.BrandName,opt=>opt.MapFrom(src=>src.ProductBrand.Name))
                .ForMember(Dist=>Dist.TypeName,opt=>opt.MapFrom(src=>src.ProductType.Name))
                .ForMember(Dist => Dist.PictureUrl, opt => opt.MapFrom(src => $"https://localhost:7030/{src.PictureUrl}"));

            CreateMap<ProductBrand, BrandDto>();
            CreateMap<ProductType, TypeDto>();

        }
    }
}
