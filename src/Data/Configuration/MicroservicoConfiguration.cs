using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Data.Configuration;

public class MicroservicoConfiguration : IEntityTypeConfiguration<Microservico>
{
    public void Configure(EntityTypeBuilder<Microservico> builder)
    {
        builder.ToTable("Microservico");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.ProjetoMigracaoId)
               .HasColumnName("Id_Projeto_Migracao") 
               .IsRequired()
               .HasColumnType("int");
               
        builder.Property(m => m.DominioNegocioId)
               .HasColumnName("Dominio_Negocio_Id") 
               .IsRequired()
               .HasDefaultValue(0)
               .HasColumnType("int"); 

        builder.Property(m => m.Nome)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(m => m.Descricao)
               .HasMaxLength(200);

        builder.Property(m => m.RepositorioCodigo)
               .HasMaxLength(200);

        builder.Property(m => m.Tecnologias)
               .HasMaxLength(200); 

        builder.Property(m => m.DataPrevisaoConclusao)
               .HasColumnType("Date")
               .IsRequired(false);   

        builder.Property(m => m.DataConclusao)
               .HasColumnType("Date")
               .IsRequired(false); 

        builder.Property(m => m.Status)
               .HasColumnType("int");

        builder.HasOne(m => m.Projeto)
               .WithMany(p => p.Microservicos)
               .HasForeignKey(e => e.ProjetoMigracaoId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Equipe)
               .WithMany(e => e.MicroservicosSobResponsabilidade)
               .HasForeignKey(e => e.EquipeResponsavelId)
               .OnDelete(DeleteBehavior.Restrict);                                                                                                                    
    }
}

