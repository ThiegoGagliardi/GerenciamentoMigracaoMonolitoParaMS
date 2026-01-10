
using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;

public class EtapaMigracao
{
    public int Id { get; set; }
    public int ProjetoMigracaoId { get; set; }
    public string NomeEtapa { get; set; } = string.Empty;
    public string Observacoes { get; set; } = string.Empty;
    public DateTime? DataInicio { get; set; }
    public DateTime? DataFimPrevista { get; set; }
    public DateTime? DataFimEfetiva { get; set; }
    public EtapaStatus Status { get; set; }  

    public ProjetoMigracao? Projeto { get; set; }      
}
