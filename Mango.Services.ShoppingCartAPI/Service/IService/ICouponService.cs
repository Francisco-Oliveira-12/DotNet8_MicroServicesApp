using Mango.Services.ShoppingCartAPI.Models.Dto;

namespace Mango.Services.ShoppingCartAPI.Service.IService
{
    /// <summary>
    /// Responsible to load the Coupon information from the CouponAPI microservice.
    /// </summary>
    public interface ICouponService
    {
        Task<CouponDto> GetCoupon(string couponCode);
    }
}
