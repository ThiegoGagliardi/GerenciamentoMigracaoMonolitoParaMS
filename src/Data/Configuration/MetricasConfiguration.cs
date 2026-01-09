using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Data.Configuration;

public class MetricasConfiguration : IEntityTypeConfiguration<Metricas>
{
    public void Configure(EntityTypeBuilder<Metricas> builder)
    {
         builder.ToTable("Metricas");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.ProjetoMigracaoId)
               .HasColumnName("Id_Projeto_Migracao") 
               .IsRequired();

        builder.Property(m => m.ValorMeta)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(m => m.ValorAtual)
               .IsRequired()
               .HasMaxLength(100);
    }
}