using AutoMapper;
using Microsoft.Extensions.Logging;
using Mango.Services.ShoppingCartAPI.Models;
using Mango.Services.ShoppingCartAPI.Models.Dto;

namespace Mango.Services.ShoppingCartAPI
{
    public static class MappingConfig
    {
        public static MapperConfiguration RegisterMaps(ILoggerFactory loggerFactory)
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<CartHeaderDto, CartHeader>().ReverseMap();
                config.CreateMap<CartDetailsDto, CartDetails>().ReverseMap();
            }, loggerFactory);

            return mappingConfig;
        }
    }
}
