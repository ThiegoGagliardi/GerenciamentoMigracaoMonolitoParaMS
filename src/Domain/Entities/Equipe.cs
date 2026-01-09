
using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;

public class Equipe
{

    public int Id { get; set; }
    public int ProjetoMigracaoId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string LiderEquipe { get; set; } = string.Empty;

    public ProjetoMigracao? Projeto { get; set; }    
    public List<MembroEquipe> Membros { get; set; } = new List<MembroEquipe>();
    public List<Microservico> MicroservicosSobResponsabilidade { get; set; } = new List<Microservico>();
}