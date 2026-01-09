
using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;

public class MembroEquipe
{
    public int Id { get; set; }

     public int IdEquipe { get; set; }    
    public string Nome { get; set; } = string.Empty;
    public PosicaoEquipe Posicao { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty; 

    public Equipe? Equipe { get; set; }
}