namespace TaskStream.Contract.Models
{
    public class ErrorResponse
    {
        
        public int Status { get; private set; } = 404;
        public string Message { get; private set; }
        private ErrorResponse(int status, string message)
        {
            Status = status;
            Message = message;
        }

        public static ErrorResponse NotFound(string message) => new ErrorResponse(404, message);
        public static ErrorResponse BadRequest(string message) => new ErrorResponse(400, message);
        public static ErrorResponse BadRequestNull(string param) => new ErrorResponse(400, $"{param} - canot be null");
        public static ErrorResponse InternalError(string message) => new ErrorResponse(500, message);
        public static ErrorResponse UnexpectedError() => new ErrorResponse(500, "Unexpected Error");
    }
}
