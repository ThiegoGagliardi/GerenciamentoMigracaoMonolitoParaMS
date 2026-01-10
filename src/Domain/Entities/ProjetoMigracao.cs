using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;

public class ProjetoMigracao
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    public string Responsavel { get; set; } = string.Empty;

    public Decimal OrcamentoPrevisto { get; set; }

    public Decimal OrcamentoGasto { get; set; }

    public DateTime? DataInicio { get; set; }

    public DateTime? DataFimPrevisto { get; set; }

    public DateTime? DataFimEfetiva { get; set; }

    public string JustificativaNegocio { get; set; } = string.Empty;

    public string TecnologiasBackEnd { get; set; } = string.Empty;

    public string TecnologiasFrontEnd { get; set; } = string.Empty;

    public StatusProjeto Status { get; set; }

    public List<DominioNegocio> DominiosNegocios { get; set; } = new List<DominioNegocio>();
    public List<Microservico> Microservicos { get; set; } = new List<Microservico>();
    public List<Equipe> Equipes { get; set; } = new List<Equipe>();
    public List<Metricas> Metricas { get; set; } = new List<Metricas>();
    public List<ObjetivoMigracao> Objetivos { get; set; } = new List<ObjetivoMigracao>();
    public List<EtapaMigracao> Etapas { get; set; } = new List<EtapaMigracao>();        

}