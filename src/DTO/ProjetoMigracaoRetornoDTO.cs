using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;

namespace GerenciamentoMigracaoMonolitoParaMS.src.DTO;

public class ProjetoMigracaoRetornoDTO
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

    public string TecnologiasBackend { get; set; } = string.Empty;

    public string TecnologiasFrontend { get; set; }= string.Empty;

    public string Status { get; set; } = string.Empty;

    public List<string> ObjetivosIds { get; set; } = new List<string>();
    public List<string> DominiosIds { get; set; } = new List<string>();
    public List<string> MicroservicosIds { get; set; } = new List<string>();
    public List<string> MetricasIds { get; set; } = new List<string>();
    public List<string> EquipesEnvolvidasIds { get; set; } = new List<string>();    

    public List<string> EtapasIds { get; set; } = new List<string>();  
}