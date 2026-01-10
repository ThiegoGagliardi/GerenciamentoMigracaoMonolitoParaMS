

namespace GerenciamentoMigracaoMonolitoParaMS.src.DTO;

public class EtapaMigracaoAtualizacaoEnvioDTO
{

    public string NomeEtapa { get; set; } = string.Empty;
    public string Observacoes { get; set; } = string.Empty;
    public DateTime? DataInicio { get; set; }
    public DateTime? DataFimPrevista { get; set; }
    public DateTime? DataFimEfetiva { get; set; }
    public string Status { get; set; } = string.Empty;
}
