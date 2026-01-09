using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;

namespace GerenciamentoMigracaoMonolitoParaMS.src.DTO;

public class ObjetivoMigracaoCadastroEnvioDTO
{    
    public int ProjetoMigracaoId { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;    

    public string Tipo { get; set; } = string.Empty;    

    public string Prioridade { get; set; } = string.Empty;    

    public string Status { get; set; }  = string.Empty;
}