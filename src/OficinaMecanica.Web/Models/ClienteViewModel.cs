using System.ComponentModel.DataAnnotations;
using OficinaMecanica.Domain.Entities;

namespace OficinaMecanica.Web.Models;

public class ClienteViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o telefone.")]
    [StringLength(20)]
    [Phone(ErrorMessage = "Telefone inválido.")]
    public string Telefone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [StringLength(150)]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Data de cadastro")]
    public DateOnly DataCadastro { get; set; }

    [Display(Name = "Qtd. de OS")]
    public int QuantidadeOrdens { get; set; }

    public static ClienteViewModel FromEntity(Cliente c) => new()
    {
        Id = c.Id,
        Nome = c.Nome,
        Telefone = c.Telefone,
        Email = c.Email,
        DataCadastro = c.DataCadastro,
        QuantidadeOrdens = c.OrdensServico.Count
    };

    public Cliente ToEntity() => new()
    {
        Id = Id,
        Nome = Nome,
        Telefone = Telefone,
        Email = Email
    };
}
