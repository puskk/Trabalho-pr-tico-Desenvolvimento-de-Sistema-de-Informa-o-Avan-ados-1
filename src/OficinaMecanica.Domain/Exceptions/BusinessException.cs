namespace OficinaMecanica.Domain.Exceptions;

/// <summary>
/// Exceção lançada quando uma regra de negócio é violada.
/// </summary>
public class BusinessException : Exception
{
    public BusinessException(string message) : base(message) { }
}
