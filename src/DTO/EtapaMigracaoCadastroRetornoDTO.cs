using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;

namespace GerenciamentoMigracaoMonolitoParaMS.src.DTO;
public class EtapaMigracaoCadastroRetornoDTO
{   
    public string Id { get; set; } = string.Empty; 
    public string NomeEtapa { get; set; } = string.Empty;
    public string DataInicio { get; set; } = string.Empty;
    public string DataFimPrevista { get; set; } = string.Empty;
    public string DataFimEfetiva { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Observacoes { get; set; } = string.Empty;
}