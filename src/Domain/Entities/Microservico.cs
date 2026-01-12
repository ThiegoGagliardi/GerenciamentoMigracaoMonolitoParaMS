using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;

public class Microservico 
{
    public int Id { get; set; }
    public int ProjetoMigracaoId { get; set; } 
    public int EquipeResponsavelId { get; set; }
	public int DominioNegocioId { get; set; }

    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string RepositorioCodigo { get; set; } = string.Empty;
    public string Tecnologias { get; set; } = string.Empty;
    public MicroservicoStatus Status { get; set; }
    public DateTime? DataPrevisaoConclusao { get; set; }
    public DateTime? DataConclusao { get; set; }
    public ProjetoMigracao? Projeto { get; set; }
    public Equipe? Equipe { get; set; }
	public DominioNegocio? DominioNegocio { get; set; }
}