using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System.Net;

using GerenciamentoMigracaoMonolitoParaMS.src.Data;
using GerenciamentoMigracaoMonolitoParaMS.src.DTO;
using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;
using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;


namespace GerenciamentoMigracaoMonolitoParaMS.src.Controllers;

[ApiController]
[Route("[controller]")]  
public class MicroservicoController : ControllerBase
{
    private MigracaoMonolitoParaMSDBContext _context;

    public MicroservicoController(MigracaoMonolitoParaMSDBContext context)
    {
        this._context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Microservico>>> GetAsync([FromQuery] int? pagina, 
                                                                  [FromQuery] int? quantidade)
    {
        pagina = pagina ?? 1;
        quantidade = quantidade ?? 10;

         var microservicos = await this._context.Microservicos
                                  .Skip(((int)pagina - 1) * (int)quantidade)
                                  .Take((int)quantidade)
                                  .ToListAsync();

        return microservicos;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MicroservicoRetornoDTO>> GetAsync(int id)
    {

        var microservicos = await _context.Microservicos
                                          .Include(m => m.Equipe)
                                          .Include(m => m.DominioNegocio)
                                          .FirstOrDefaultAsync(c => c.Id == id);

        if (microservicos == null)        
            return NotFound();

        MicroservicoRetornoDTO microservicosDTO = new ()
        {
            Id = microservicos.Id,
            ProjetoMigracaoId = microservicos.ProjetoMigracaoId,
            IdEquipe = microservicos.Equipe.Id,
            DominioNegocioId = microservicos.DominioNegocio.Id,
            DominioNegocio = microservicos.DominioNegocio.Nome,
            Equipe = microservicos.Equipe.Nome,
            Nome = microservicos.Nome,
            Descricao = microservicos.Descricao,
            RepositorioCodigo = microservicos.RepositorioCodigo,
            Tecnologias = microservicos.Tecnologias ,
            Status = microservicos.Status.ToString(),
            DataPrevisaoConclusao = microservicos.DataPrevisaoConclusao,
            DataConclusao = microservicos.DataConclusao
        };      

        return microservicosDTO; 
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {

        var microservico = await _context.Microservicos
                                        .FirstOrDefaultAsync(d => d.Id == id);

        if (microservico == null)
            return NotFound();

        _context.Microservicos.Remove(microservico);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost]
    public async Task<IActionResult> PostAsync(MicroservicoCadastroEnvioDTO novoMicroservicoDTO)
    {
        Microservico novoMicroservico =  new ()
        {
            ProjetoMigracaoId = novoMicroservicoDTO.ProjetoMigracaoId,

            DominioNegocioId =  novoMicroservicoDTO.DominioNegocioId,
                       
            EquipeResponsavelId = novoMicroservicoDTO.EquipeResponsavelId,

            Nome = novoMicroservicoDTO.Nome,
 
            Descricao = novoMicroservicoDTO.Descricao,
            
            RepositorioCodigo = novoMicroservicoDTO.RepositorioCodigo,
           
            Tecnologias = novoMicroservicoDTO.Tecnologias,

            Status = (MicroservicoStatus)Enum.Parse(typeof(MicroservicoStatus),  novoMicroservicoDTO.Status, true),
                       
            DataPrevisaoConclusao = novoMicroservicoDTO.DataPrevisaoConclusao
        };

        await _context.Microservicos.AddAsync(novoMicroservico);
        await _context.SaveChangesAsync();
        return CreatedAtAction("Get", new { id = novoMicroservico.Id }, novoMicroservico);        
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, MicroservicoAtualizacaoEnvioDTO microservico)
    {
        var microservicoLocalizado = await _context.Microservicos                                              
                                        .FirstOrDefaultAsync(d => d.Id == id);

        if (microservicoLocalizado == null)
            return NotFound();

        microservicoLocalizado.EquipeResponsavelId = microservico.IdEquipe;        
        microservicoLocalizado.Nome = microservico.Nome;
        microservicoLocalizado.Descricao = microservico.Descricao;
        microservicoLocalizado.RepositorioCodigo = microservico.RepositorioCodigo;
        microservicoLocalizado.Tecnologias = microservico.Tecnologias;
        microservicoLocalizado.Status = (MicroservicoStatus)Enum.Parse(typeof(MicroservicoStatus),  microservico.Status, true);
        microservicoLocalizado.DataPrevisaoConclusao = microservico.DataPrevisaoConclusao;
        microservicoLocalizado.DataConclusao = microservico.DataConclusao;
        
        _context.Microservicos.Update(microservicoLocalizado);
        await _context.SaveChangesAsync();

        return CreatedAtAction("Get", new { id = microservicoLocalizado.Id }, microservicoLocalizado);
    }    
}