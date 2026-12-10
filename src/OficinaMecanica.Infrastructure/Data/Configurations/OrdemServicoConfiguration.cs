using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OficinaMecanica.Domain.Entities;

namespace OficinaMecanica.Infrastructure.Data.Configurations;

public class OrdemServicoConfiguration : IEntityTypeConfiguration<OrdemServico>
{
    public void Configure(EntityTypeBuilder<OrdemServico> builder)
    {
        builder.ToTable("ordens_servico");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Descricao).IsRequired().HasMaxLength(250);
        builder.Property(o => o.Valor).IsRequired().HasPrecision(10, 2);
        builder.Property(o => o.DataEntrada).IsRequired();
        builder.Property(o => o.ClienteId).IsRequired();
    }
}
