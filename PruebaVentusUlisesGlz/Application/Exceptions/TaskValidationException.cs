namespace PruebaVentusUlisesGlz.Application.Exceptions;

public class TaskValidationException : Exception
{
    public int StatusCode { get; }
    public TaskValidationException(string message) : this(message, 400)
    {
    }
    public TaskValidationException(string message, int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }
}
