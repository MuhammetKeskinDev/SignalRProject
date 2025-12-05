using AutoMapper;
using SignalEntityLayer.DAL.Entities;
using SignalRDtoLayer.ProductDtos;

namespace SignalRApi.Mapping
{
    public class ProductMapping : Profile
    {
        public ProductMapping()
        {
            CreateMap<Product,ResultProductDto>().ReverseMap();
            CreateMap<Product,CreateProductDto>().ReverseMap();
            CreateMap<Product,UpdateProductDto>().ReverseMap();
            CreateMap<Product,GetProductDto>().ReverseMap();
            CreateMap<Product,GetCategoryWithProductDto>().ReverseMap();
        }
    }
}
