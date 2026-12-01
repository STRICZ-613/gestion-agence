namespace TravelAgency.App.Server.Services;

/// <summary>
/// A business-rule error with an HTTP status. ServerHost turns it into { "error": message }.
/// Throw it from any service (400 rule broken, 403 forbidden, 404 not found, 409 conflict).
/// </summary>
public class ServiceException : Exception
{
    public int StatusCode { get; }

    public ServiceException(string message, int statusCode = 400) : base(message)
        => StatusCode = statusCode;

    public static ServiceException NotFound(string what) => new($"{what} not found.", 404);
    public static ServiceException Forbidden() => new("You are not allowed to do this.", 403);
}
