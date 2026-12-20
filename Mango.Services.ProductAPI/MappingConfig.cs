using AutoMapper;
using Microsoft.Extensions.Logging;
using Mango.Services.ProductAPI.Models;
using Mango.Services.ProductAPI.Models.Dto;

namespace Mango.Services.ProductAPI
{
    public static class MappingConfig
    {
        public static MapperConfiguration RegisterMaps(ILoggerFactory loggerFactory)
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<ProductDto, Product>().ReverseMap();
            }, loggerFactory);

            return mappingConfig;
        }
    }
}
