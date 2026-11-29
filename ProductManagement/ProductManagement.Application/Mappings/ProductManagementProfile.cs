using AutoMapper;
using ProductManagement.Application.Commands;
using ProductManagement.Application.DTOs;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.ValueObjects;

namespace ProductManagement.Application.Mappings
{
    public class ProductManagementProfile : Profile
    {
        public ProductManagementProfile()
        {
            // CreateMap<Source, Destination>();
            CreateMap<Product, ProductResponse>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Value))
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value.Value));

            CreateMap<CommandCreateProduct, Product>().
                ConstructUsing(dest => new Product(
                    dest.ProductionDate,
                    dest.ExpirationDate, 
                    new ProductName(dest.Name),
                    new ProductValue(dest.Value),
                    dest.Type
                    ));
        }
    }
}
