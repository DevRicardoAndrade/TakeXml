namespace TakeXml.Application.Response
{
    public class ApiResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public object? Data { get; set; }

        private ApiResponse(bool success, string? message = null)
        {
            Success = success;
            Message = message;
        }

        private ApiResponse(object? data, bool success = true, string? message = null)
        {
            Success = success;
            Message = message;
            Data = data;
        }

        public static ApiResponse SuccessResponse<T>(T data, string? message = null)
        {
            return new ApiResponse(data, true, message);
        }

        public static ApiResponse FailureResponse(string? message = null)
        {
            return new ApiResponse(false, message);
        }
    }
}
