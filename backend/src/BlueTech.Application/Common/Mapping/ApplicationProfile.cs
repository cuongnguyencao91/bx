using AutoMapper;
using BlueTech.Application.Products.Queries.GetProducts;
using BlueTech.Domain.Entities;

namespace BlueTech.Application.Common.Mapping;

public sealed class ApplicationProfile : Profile
{
    public ApplicationProfile()
    {
        CreateMap<Product, ProductDto>();
    }
}
