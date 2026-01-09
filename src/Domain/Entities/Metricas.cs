using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;


namespace GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;

public class Metricas
{
    public int Id { get; set; }
    public int ProjetoMigracaoId { get; set; }    
    public string Nome { get; set; } = string.Empty;
    public string ValorMeta { get; set; } = string.Empty;
    public string ValorAtual { get; set; } = string.Empty;

    public ProjetoMigracao? Projeto { get; set; }
}