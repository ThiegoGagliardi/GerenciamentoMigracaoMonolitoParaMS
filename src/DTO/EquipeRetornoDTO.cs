namespace GerenciamentoMigracaoMonolitoParaMS.src.DTO;

public class EquipeRetornoDTO
{
    public int Id { get; set; }
    public int ProjetoMigracaoId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string LiderEquipe { get; set; } = string.Empty;
    public List<string> MembrosIds { get; set; } = [];
    public List<string> MicrosservicosIds { get; set; } = [];
}