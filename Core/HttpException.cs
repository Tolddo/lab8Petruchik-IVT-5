namespace Lab8Petruchik.Core;

public sealed class HttpException : Exception
{
    public int StatusCode { get; }
    public string Description { get; }

    public HttpException(int statusCode, string description) : base(description)
    {
        StatusCode = statusCode;
        Description = description;
    }
}
