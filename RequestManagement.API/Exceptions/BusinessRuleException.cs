namespace RequestManagement.API.Exceptions;

/// <summary>
/// Thrown when an application business rule is violated (HTTP 422).
/// </summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message) { }
}
