using Mango.Services.ShoppingCartAPI.Models.Dto;

namespace Mango.Services.ShoppingCartAPI.Service.IService
{
    /// <summary>
    /// Responsible to load the product information from the ProductAPI microservice.
    /// </summary>
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetProducts();
    }
}
