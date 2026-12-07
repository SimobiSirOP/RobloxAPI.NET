using RobloxCloudApi.APITypes;

namespace RobloxCloudApi.ErrorHandling.Exceptions;

public class RobloxApiException : Exception
{
    public RobloxApiException()
    {
    }

    public RobloxApiException(HttpResponseMessage response, string message) : base(message)
    {
    }

    public RobloxApiException(HttpResponseMessage response, string message, Exception inner) : base(message, inner)
    {
    }
}