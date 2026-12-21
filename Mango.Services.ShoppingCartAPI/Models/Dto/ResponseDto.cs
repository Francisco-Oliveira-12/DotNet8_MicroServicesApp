namespace Mango.Services.ShoppingCartAPI.Models.Dto
{
    //Common Response
    public class ResponseDto
    {
        public object? Result { get; set; }
        public bool IsSuccess { get; set; } = true; //Default value = true
        public string Message { get; set; } = "";
    }
}
