
namespace GerenciamentoMigracaoMonolitoParaMS.src.DTO;

public class MicroservicoAtualizacaoEnvioDTO
{    
    public int IdEquipe { get; set; }     
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string RepositorioCodigo { get; set; } = string.Empty;
    public string Tecnologias { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? DataPrevisaoConclusao { get; set; }
    public DateTime? DataConclusao { get; set; }
}