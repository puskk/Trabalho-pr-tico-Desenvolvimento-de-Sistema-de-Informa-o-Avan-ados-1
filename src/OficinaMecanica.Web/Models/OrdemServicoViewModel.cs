using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using OficinaMecanica.Domain.Entities;

namespace OficinaMecanica.Web.Models;

public class OrdemServicoViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe a descrição do serviço.")]
    [StringLength(250)]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o valor.")]
    [Range(0.01, 100000, ErrorMessage = "O valor deve estar entre R$ 0,01 e R$ 100.000,00.")]
    [DataType(DataType.Currency)]
    public decimal Valor { get; set; }

    [Required(ErrorMessage = "Informe a data de entrada.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de entrada")]
    public DateOnly DataEntrada { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required(ErrorMessage = "Selecione o cliente.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione o cliente.")]
    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }

    [Display(Name = "Cliente")]
    public string? ClienteNome { get; set; }

    [ValidateNever]
    public SelectList? Clientes { get; set; }

    public static OrdemServicoViewModel FromEntity(OrdemServico o) => new()
    {
        Id = o.Id,
        Descricao = o.Descricao,
        Valor = o.Valor,
        DataEntrada = o.DataEntrada,
        ClienteId = o.ClienteId,
        ClienteNome = o.Cliente?.Nome
    };

    public OrdemServico ToEntity() => new()
    {
        Id = Id,
        Descricao = Descricao,
        Valor = Valor,
        DataEntrada = DataEntrada,
        ClienteId = ClienteId
    };
}
