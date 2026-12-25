using Mango.Services.OrderAPI.Models.Dto;

namespace Mango.Services.OrderAPI.Service.IService
{
    /// <summary>
    /// Responsible to load the product information from the ProductAPI microservice.
    /// </summary>
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetProducts();
    }
}
