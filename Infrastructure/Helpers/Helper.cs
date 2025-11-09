using Core.DTOs;

namespace Infrastructure.Helpers;

public class Helper
{
    public static ErrorResponse GenerateError(string message, string statusCode) => new()
    {
        Message = message ?? "An error occurred",
        StatusCode = statusCode ?? "400",
    };
}
