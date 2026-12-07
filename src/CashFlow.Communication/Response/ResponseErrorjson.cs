namespace CashFlow.Communication.Response;

public class ResponseErrorjson
{
    public List<string> ErrorMessages { get; set; }

    public ResponseErrorjson(List<string> errorMessages)
    {
        ErrorMessages = errorMessages;
    }

    public ResponseErrorjson(string message)
    {
        ErrorMessages = [message];
    }
}
