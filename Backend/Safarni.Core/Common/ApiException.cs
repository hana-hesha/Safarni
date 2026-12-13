namespace Safarni.Core.Common;

/// <summary>Business error with an HTTP status and a stable machine-readable code (the frontend translates the code).</summary>
public class ApiException : Exception
{
    public int StatusCode { get; }
    public string Code { get; }
    public ApiException(int statusCode, string code, string? message = null) : base(message ?? code)
    {
        StatusCode = statusCode;
        Code = code;
    }
}
