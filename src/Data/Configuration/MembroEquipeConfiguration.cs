using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Data.Configuration;

public class MembroEquipeConfiguration : IEntityTypeConfiguration<MembroEquipe>
{
    public void Configure(EntityTypeBuilder<MembroEquipe> builder)
    {
        builder.ToTable("Membro_Equipe");

        builder.HasKey(e => e.Id);         

        builder.Property(e => e.Nome)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(e => e.Email)               
               .HasMaxLength(100);

        builder.Property(e => e.Telefone)               
               .HasMaxLength(100);

        builder.Property(e => e.Posicao)
               .HasColumnType("int");                

        builder.HasOne(e => e.Equipe)
               .WithMany(me => me.Membros)
               .HasForeignKey(e => e.IdEquipe)
               .OnDelete(DeleteBehavior.Restrict);  
    }
}