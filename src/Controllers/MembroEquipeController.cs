using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using GerenciamentoMigracaoMonolitoParaMS.src.Data;
using GerenciamentoMigracaoMonolitoParaMS.src.DTO;
using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;
using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Controllers;

[ApiController]
[Route("[controller]")]
public class MembroEquipeController : ControllerBase
{
    private MigracaoMonolitoParaMSDBContext _context;

    public MembroEquipeController(MigracaoMonolitoParaMSDBContext context)
    {
        this._context = context;
    }

    [HttpPost]
    public async Task<IActionResult> PostAsync(MembroEquipeCadastroEnvioDTO novoMembroDTO)
    {
        MembroEquipe novoMembro = new()
        {
            IdEquipe = novoMembroDTO.IdEquipe,
            Nome = novoMembroDTO.Nome,
            Email = novoMembroDTO.Email,
            Telefone = novoMembroDTO.Telefone,
            Posicao = (PosicaoEquipe)Enum.Parse(typeof(PosicaoEquipe), novoMembroDTO.Posicao, true)
        };

        await _context.MembrosEquipe.AddAsync(novoMembro);
        await _context.SaveChangesAsync();
        return CreatedAtAction("Get", new { id = novoMembro.Id }, novoMembro);
    }

    [HttpGet]
    public async Task<ActionResult<List<MembroEquipe>>> GetAsync([FromQuery] int? pagina,
                                                                  [FromQuery] int? quantidade)
    {
        pagina = pagina ?? 1;
        quantidade = quantidade ?? 10;

        var membros = await this._context.MembrosEquipe
                                 .Skip(((int)pagina - 1) * (int)quantidade)
                                 .Take((int)quantidade)
                                 .ToListAsync();

        return membros;
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<MembroEquipeRetornoDTO>> GetAsync(int id)
    {
        var membroLocalizado = await _context.MembrosEquipe
                                        .Include(me => me.Equipe)
                                        .FirstOrDefaultAsync(c => c.Id == id);

        if (membroLocalizado == null)
            return NotFound();

        MembroEquipeRetornoDTO membroDTO = new()
        {
            Id = membroLocalizado.Id,
            IdEquipe = membroLocalizado.IdEquipe, 
            Equipe   = membroLocalizado.Equipe.Nome,
            Nome = membroLocalizado.Nome,
            Posicao = membroLocalizado.Posicao.ToString(),
            Email = membroLocalizado.Email,
            Telefone = membroLocalizado.Telefone
        };

        return membroDTO;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {

        var membroLocalizado = await _context.MembrosEquipe
                                        .FirstOrDefaultAsync(d => d.Id == id);

        if (membroLocalizado == null)
            return NotFound();

        _context.MembrosEquipe.Remove(membroLocalizado);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, MembrosEquipeAtualizacaoEnvioDTO membroAtualizadoDTO)
    {
        var membroLocalizado = await _context.MembrosEquipe
                                        .FirstOrDefaultAsync(d => d.Id == id);

        if (membroLocalizado == null)
            return NotFound();
            
        membroLocalizado.Nome = membroAtualizadoDTO.Nome;
        membroLocalizado.Email = membroAtualizadoDTO.Email;
        membroLocalizado.Telefone = membroAtualizadoDTO.Telefone;
        membroLocalizado.Posicao = (PosicaoEquipe)Enum.Parse(typeof(PosicaoEquipe), 
                                                                   membroAtualizadoDTO.Posicao, true);        

        _context.MembrosEquipe.Update(membroLocalizado);
        await _context.SaveChangesAsync();

        return CreatedAtAction("Get", new { id = membroLocalizado.Id }, membroLocalizado);
    }
}