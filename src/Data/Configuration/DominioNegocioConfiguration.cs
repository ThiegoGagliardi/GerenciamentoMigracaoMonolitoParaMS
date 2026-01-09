using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Data.Configuration;

public class DominioNegocioConfiguration : IEntityTypeConfiguration<DominioNegocio>
{
    public void Configure(EntityTypeBuilder<DominioNegocio> builder)
    {
        builder.ToTable("Dominio_Negocio");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.ProjetoMigracaoId)
               .HasColumnName("Id_Projeto_Migracao") 
               .IsRequired()
               .HasColumnType("int");                 

        builder.Property(p => p.Nome)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(p => p.Descricao)               
               .HasMaxLength(100);

        builder.Property(p => p.ResponsavelDominio)
               .HasColumnName("Responsavel_Dominio")                
               .HasMaxLength(100);

        builder.Property(p => p.StatusMigracao)
               .HasColumnName("Status_Migracao")  
               .HasColumnType("int"); 

        builder.HasOne(d => d.Projeto)
               .WithMany(d => d.DominiosNegocios)
               .HasForeignKey(d => d.ProjetoMigracaoId)
               .OnDelete(DeleteBehavior.Restrict);                                                       
    }
}