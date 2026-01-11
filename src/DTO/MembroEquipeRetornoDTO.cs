

namespace GerenciamentoMigracaoMonolitoParaMS.src.DTO;

public class MembroEquipeRetornoDTO
{
    public int Id { get; set; }
    public int IdEquipe { get; set; }
    public string Equipe { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Posicao { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty; 
}