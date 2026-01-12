using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;

public class DominioNegocio
{
     public int Id { get; set; }
     public int ProjetoMigracaoId { get; set; }
     public string Nome { get; set; } = string.Empty;
     public string Descricao { get; set; } = string.Empty;
     public string ResponsavelDominio { get; set; } = string.Empty;
     public DominioStatusMigracao StatusMigracao { get; set; }
     public ProjetoMigracao? Projeto { get; set; }     
	 public Microservico? Microservico { get; set; }     
}