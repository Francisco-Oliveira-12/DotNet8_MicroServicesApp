using static Mango.Web.Utility.SD;

namespace Mango.Web.Models
{
    public class RequestDto
    {
        public ApiType ApiType { get; set; } = ApiType.GET; //Defines if it is a Get, Post, Put or Delete
        public string Url { get; set; }
        public object Data { get; set; } //Data will be populated when we are posting or updating some record
        public string AccessToken { get; set; } //Used for authentication and authorization
    }
}
