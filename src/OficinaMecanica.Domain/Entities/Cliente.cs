namespace OficinaMecanica.Domain.Entities;

/// <summary>
/// Entidade pai: cliente da oficina mecânica.
/// Um cliente pode possuir várias ordens de serviço (1:N).
/// </summary>
public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateOnly DataCadastro { get; set; }

    // Navegação 1:N
    public ICollection<OrdemServico> OrdensServico { get; set; } = new List<OrdemServico>();
}
