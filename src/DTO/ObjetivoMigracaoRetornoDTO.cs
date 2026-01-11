

namespace GerenciamentoMigracaoMonolitoParaMS.src.DTO;

public class ObjetivoMigracaoRetornoDTO
{
    public int Id { get; set; }

    public int ProjetoMigracaoId { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    public string Tipo { get; set; } = string.Empty;

    public string Prioridade { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

}
