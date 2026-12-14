namespace InventoryManagementAPI.Services;

public sealed class ApiException(string message, int statusCode) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

public static class ApiExceptionFactory
{
    public static ApiException NotFound(string message) => new(message, StatusCodes.Status404NotFound);
    public static ApiException BadRequest(string message) => new(message, StatusCodes.Status400BadRequest);
    public static ApiException Conflict(string message) => new(message, StatusCodes.Status409Conflict);
}
