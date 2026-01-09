using Microsoft.EntityFrameworkCore;

using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;
using GerenciamentoMigracaoMonolitoParaMS.src.Data.Configuration;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Data;

public class MigracaoMonolitoParaMSDBContext : DbContext
{    
    public DbSet<ProjetoMigracao> ProjetosMigracao { get; set; }
    public DbSet<ObjetivoMigracao> ObjetivosMigracao { get; set; }
    public DbSet<DominioNegocio> DominiosNegocio { get; set; }
    public DbSet<Microservico> Microservicos { get; set; }
    public DbSet<EtapaMigracao> EtapasMigracao { get; set; }
    public DbSet<Metricas> Metricas { get; set; }
    public DbSet<Equipe> Equipes { get; set; }
    public DbSet<MembroEquipe> MembrosEquipe{ get; set; }

    public MigracaoMonolitoParaMSDBContext(DbContextOptions options) : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfiguration(new ProjetosMigracaoConfiguration());
        builder.ApplyConfiguration(new DominioNegocioConfiguration());
        builder.ApplyConfiguration(new EquipeConfiguration());
        builder.ApplyConfiguration(new MembroEquipeConfiguration());
        builder.ApplyConfiguration(new MicroservicoConfiguration());
        builder.ApplyConfiguration(new ObjetivoMigracaoConfiguration());
        builder.ApplyConfiguration(new MetricasConfiguration());
        builder.ApplyConfiguration(new EtapaMigracaoConfiguration());
    }    
}