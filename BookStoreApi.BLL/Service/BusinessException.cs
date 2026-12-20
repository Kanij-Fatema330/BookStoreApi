namespace BookStoreApi.BLL.Service;

// Service-e kono rule bhonge gele eta throw korbo. Program.cs er middleware eta dhore
// clear message soho 400 (ba 403) return korbe. Controller-e try/catch lagbe na.
public class BusinessException : Exception
{
    public int StatusCode { get; }
    public BusinessException(string message, int statusCode = 400) : base(message)
    {
        StatusCode = statusCode;
    }
}
