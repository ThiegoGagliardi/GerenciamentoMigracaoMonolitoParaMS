using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Data.Configuration;

public class EtapaMigracaoConfiguration : IEntityTypeConfiguration<EtapaMigracao>
{
    public void Configure(EntityTypeBuilder<EtapaMigracao> builder)
    {
         builder.ToTable("Etapa_Migracao");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.ProjetoMigracaoId)
               .HasColumnName("Id_Projeto_Migracao") 
               .IsRequired();

        builder.Property(e => e.NomeEtapa)
               .IsRequired()
               .HasMaxLength(100);             

        builder.Property(m => m.DataInicio)
               .HasColumnType("Date")
               .IsRequired(false);   

        builder.Property(m => m.DataFimPrevista)
               .HasColumnType("Date")
               .IsRequired(false); 

        builder.Property(m => m.DataFimEfetiva)
               .HasColumnType("Date")
               .IsRequired(false);               

        builder.Property(e => e.Status)
               .HasColumnName("Status")  
               .HasColumnType("int");                                                    
    }
}