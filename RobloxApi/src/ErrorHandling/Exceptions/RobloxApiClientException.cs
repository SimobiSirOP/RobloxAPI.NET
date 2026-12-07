namespace RobloxCloudApi.ErrorHandling.Exceptions;

public class RobloxApiClientException : Exception
{
    public RobloxApiClientException()
    {
    }

    public RobloxApiClientException(string message) : base(message)
    {
    }

    public RobloxApiClientException(string message, Exception inner) : base(message, inner)
    {
    }
}