using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OficinaMecanica.Domain.Entities;

namespace OficinaMecanica.Infrastructure.Data.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("clientes");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Nome).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Telefone).IsRequired().HasMaxLength(20);
        builder.Property(c => c.Email).IsRequired().HasMaxLength(150);
        builder.HasIndex(c => c.Email).IsUnique();
        builder.Property(c => c.DataCadastro).IsRequired();

        // Relacionamento 1:N — Cliente possui muitas Ordens de Serviço
        builder.HasMany(c => c.OrdensServico)
               .WithOne(o => o.Cliente)
               .HasForeignKey(o => o.ClienteId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
