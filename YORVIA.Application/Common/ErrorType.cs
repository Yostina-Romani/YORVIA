

namespace YORVIA.Application.Common
{
    public enum ErrorType
    {

        None = 0,

        Validation,        
        BadRequest,      
        Unauthorized,  
        Forbidden,        
        NotFound,          
        Conflict,         
        Gone,              
        PreconditionFailed,
        UnprocessableEntity, 
        TooManyRequests,
        Failure
    }
    public class Response<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }
        public ErrorType ErrorType { get; set; } = ErrorType.None;
    }
}
