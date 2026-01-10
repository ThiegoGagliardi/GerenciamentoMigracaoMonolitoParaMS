using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;

namespace GerenciamentoMigracaoMonolitoParaMS.src.DTO;
public class EtapaMigracaoCadastroEnvioDTO
{
    public int ProjetoMigracaoId { get; set; }
    public string NomeEtapa { get; set; } = string.Empty;
    public DateTime? DataInicio { get; set; }
    public DateTime? DataFimPrevista { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Observacoes { get; set; } = string.Empty;
}