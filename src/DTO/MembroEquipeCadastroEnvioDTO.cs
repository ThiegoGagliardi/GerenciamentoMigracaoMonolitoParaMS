

namespace GerenciamentoMigracaoMonolitoParaMS.src.DTO;

public class MembroEquipeCadastroEnvioDTO
{
    public int IdEquipe { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Posicao { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty; 
}