namespace Mango.Services.CouponAPI.Models.Dto
{
    //Common Response
    public class ResponseDto
    {
        public object? Result { get; set; }
        public bool IsSucess { get; set; } = true; //Default value = true
        public string Message { get; set; } = "";
    }
}
