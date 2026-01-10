using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;

namespace GerenciamentoMigracaoMonolitoParaMS.src.DTO;

public class ProjetoMigracaoCadastroEnvioDTO
{
    public string Nome { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    public string Responsavel { get; set; } = string.Empty;

    public Decimal OrcamentoPrevisto { get; set; }

    public DateTime? DataInicio { get; set; }

    public DateTime? DataFimPrevisto { get; set; }

    public string JustificativaNegocio { get; set; } = string.Empty;

    public string TecnologiasBackend { get; set; } = string.Empty;

    public string TecnologiasFrontend { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;
}