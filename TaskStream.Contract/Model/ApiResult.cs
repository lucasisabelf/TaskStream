namespace TaskStream.Contract.Models
{
    public class ApiResult<T>  
    {
        public bool Sucess => Error == null;
        public T? Value { get; private set; }
        public ErrorResponse? Error { get; set; }
        public string ApiMessage => Error != null ? Error.Message : "Sucess";

        public static ApiResult<T> Ok(T objectResult)
        {
            return new ApiResult<T>()
            {
                Value = objectResult,
            };
        }

        public static ApiResult<T> NotOk(ErrorResponse error)
        {
            return new ApiResult<T>()
            {
               Error = error,
            };
        }
    }
}
