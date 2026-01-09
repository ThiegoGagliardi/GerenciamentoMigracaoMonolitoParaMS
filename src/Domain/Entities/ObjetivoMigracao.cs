using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;

public class ObjetivoMigracao
{
    public int Id { get; set; }
    
    public int ProjetoMigracaoId { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;    

    public ObjetivoTipo Tipo { get; set; }

    public ObjetivoPrioridade Prioridade { get; set; }

    public ObjetivoStatus Status { get; set; }

    public ProjetoMigracao? Projeto { get; set; }    
};