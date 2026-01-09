using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Data.Configuration;

public class EquipeConfiguration : IEntityTypeConfiguration<Equipe>
{

    public void Configure(EntityTypeBuilder<Equipe> builder)
    {
        builder.ToTable("Equipe");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.ProjetoMigracaoId)
               .HasColumnName("Id_Projeto_Migracao") 
               .IsRequired()
               .HasColumnType("int");                 

        builder.Property(e => e.Nome)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(e => e.Descricao)               
               .HasMaxLength(100);

        builder.Property(e => e.LiderEquipe)
               .HasColumnName("Lider_Equipe")                
               .HasMaxLength(100);

        builder.HasOne(e => e.Projeto)
               .WithMany(e => e.Equipes)
               .HasForeignKey(e => e.ProjetoMigracaoId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}