namespace OficinaMecanica.Domain.Entities;

/// <summary>
/// Entidade filha: ordem de serviço aberta para um cliente.
/// </summary>
public class OrdemServico
{
    public int Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateOnly DataEntrada { get; set; }

    // Chave estrangeira + navegação
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
}
