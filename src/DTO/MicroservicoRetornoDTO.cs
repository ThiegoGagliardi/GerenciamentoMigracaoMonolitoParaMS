
namespace GerenciamentoMigracaoMonolitoParaMS.src.DTO;

public class MicroservicoRetornoDTO
{
    public int Id { get; set; }
    public int ProjetoMigracaoId { get; set; }
    public int DominioNegocioId { get; set; } 
    public int IdEquipe { get; set; } 
    public string Equipe { get; set; } = string.Empty;
    public string DominioNegocio { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string RepositorioCodigo { get; set; } = string.Empty;
    public string Tecnologias { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? DataPrevisaoConclusao { get; set; }
    public DateTime? DataConclusao { get; set; }
}