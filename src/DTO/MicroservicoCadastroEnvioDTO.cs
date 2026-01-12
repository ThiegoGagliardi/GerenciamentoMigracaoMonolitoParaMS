namespace GerenciamentoMigracaoMonolitoParaMS.src.DTO;

public class MicroservicoCadastroEnvioDTO
{
    public int ProjetoMigracaoId { get; set; }
    public int DominioNegocioId { get; set; }
    public int EquipeResponsavelId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string RepositorioCodigo { get; set; } = string.Empty;
    public string Tecnologias { get; set; }  = string.Empty;
    public string Status { get; set; }  = string.Empty;
    public DateTime? DataPrevisaoConclusao { get; set; }

}