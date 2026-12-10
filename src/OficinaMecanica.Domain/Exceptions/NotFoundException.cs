namespace OficinaMecanica.Domain.Exceptions;

/// <summary>
/// Exceção lançada quando um registro não é encontrado.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}
