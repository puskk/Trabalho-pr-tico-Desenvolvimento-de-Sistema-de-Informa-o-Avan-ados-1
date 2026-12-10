using System.ComponentModel.DataAnnotations;
using OficinaMecanica.Domain.Entities;

namespace OficinaMecanica.Web.Models;

// ---------- Ordem de Serviço ----------

public record OrdemServicoRequest(
    [Required] string Descricao,
    decimal Valor,
    DateOnly DataEntrada,
    int ClienteId)
{
    public OrdemServico ToEntity() => new()
    {
        Descricao = Descricao,
        Valor = Valor,
        DataEntrada = DataEntrada,
        ClienteId = ClienteId
    };
}

public record OrdemServicoResponse(
    int Id,
    string Descricao,
    decimal Valor,
    DateOnly DataEntrada,
    int ClienteId,
    string? ClienteNome)
{
    public static OrdemServicoResponse FromEntity(OrdemServico o) =>
        new(o.Id, o.Descricao, o.Valor, o.DataEntrada, o.ClienteId, o.Cliente?.Nome);
}

// ---------- Cliente ----------

public record ClienteRequest(
    [Required] string Nome,
    [Required] string Telefone,
    [Required] string Email)
{
    public Cliente ToEntity() => new()
    {
        Nome = Nome,
        Telefone = Telefone,
        Email = Email
    };
}

public record ClienteResponse(
    int Id,
    string Nome,
    string Telefone,
    string Email,
    DateOnly DataCadastro,
    int QuantidadeOrdens)
{
    public static ClienteResponse FromEntity(Cliente c) =>
        new(c.Id, c.Nome, c.Telefone, c.Email, c.DataCadastro, c.OrdensServico.Count);
}
