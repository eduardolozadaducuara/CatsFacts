using System.ComponentModel.DataAnnotations;

namespace CatFactsAPI.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }

        public static ApiResponse<T> CreateSuccess(T data, string? message = null)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Data = data,
                Message = message
            };
        }

        public static ApiResponse<T> CreateError(string message)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message
            };
        }

        public static ApiResponse<T> CreateError(Exception exception)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = exception.Message
            };
        }
    }

    public class ApiResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }

        public static ApiResponse CreateSuccess(string? message = null)
        {
            return new ApiResponse
            {
                Success = true,
                Message = message
            };
        }

        public static ApiResponse CreateError(string message)
        {
            return new ApiResponse
            {
                Success = false,
                Message = message
            };
        }

        public static ApiResponse CreateError(Exception exception)
        {
            return new ApiResponse
            {
                Success = false,
                Message = exception.Message
            };
        }
    }
} 