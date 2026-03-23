namespace FileManagement.Application.Common;

public sealed class ApplicationValidationException : Exception
{
    public ApplicationValidationException(string message) : base(message)
    {
    }
}