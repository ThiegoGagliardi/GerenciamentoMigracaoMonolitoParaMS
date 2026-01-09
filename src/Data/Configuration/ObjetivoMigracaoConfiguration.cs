using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Data.Configuration;

public class ObjetivoMigracaoConfiguration : IEntityTypeConfiguration<ObjetivoMigracao>
{
    public void Configure(EntityTypeBuilder<ObjetivoMigracao> builder)
    {
        builder.ToTable("Objetivo_Migracao");

        builder.HasKey(o => o.Id); 

        builder.Property(o => o.ProjetoMigracaoId)
               .HasColumnName("Id_Projeto_Migracao") 
               .IsRequired()
               .HasColumnType("int");                 

        builder.Property(o => o.Titulo)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(o => o.Descricao)
               .HasMaxLength(200);


        builder.Property(o => o.Status)
               .HasColumnType("int");   

        builder.Property(o => o.Tipo)
               .HasColumnType("int");                     

        builder.Property(o => o.Prioridade)
               .HasColumnType("int");

        builder.HasOne(m => m.Projeto)
               .WithMany(p => p.Objetivos)
               .HasForeignKey(e => e.ProjetoMigracaoId)
               .OnDelete(DeleteBehavior.Restrict);                                                                                                                 
    }
}