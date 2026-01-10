using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Data.Configuration;

public class ProjetosMigracaoConfiguration : IEntityTypeConfiguration<ProjetoMigracao>
{
    public void Configure(EntityTypeBuilder<ProjetoMigracao> builder)
    {
        builder.ToTable("Projeto_Migracao");

        builder.HasKey(p => p.Id);        
             
        builder.Property(p => p.Nome)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(p => p.Descricao)               
               .HasMaxLength(100);

        builder.Property(p => p.Responsavel)               
               .HasMaxLength(100);

        builder.Property(p => p.JustificativaNegocio)
               .HasColumnName("Justificativa_Negocio")               
               .HasMaxLength(100);

        builder.Property(p => p.TecnologiasBackEnd)
               .HasColumnName("Tecnologias_Backend")               
               .HasMaxLength(100);     

        builder.Property(p => p.TecnologiasFrontEnd)
               .HasColumnName("Tecnologias_FrontEnd") 
               .HasMaxLength(100);            

        builder.Property(p => p.DataInicio)
               .HasColumnType("Date")
               .IsRequired(false);

        builder.Property(p => p.DataFimPrevisto)
               .HasColumnType("Date")
               .IsRequired(false);

        builder.Property(p => p.DataFimEfetiva)
               .HasColumnType("Date")
               .IsRequired(false);                

        builder.Property(p => p.OrcamentoPrevisto)
               .HasColumnType("decimal(12,4)")
               .HasDefaultValue(0);  

        builder.Property(p => p.OrcamentoGasto)
               .HasColumnType("decimal(12,4)")
               .HasDefaultValue(0); 

        builder.Property(p => p.Status)
               .HasColumnType("int");                                       
    }
}
