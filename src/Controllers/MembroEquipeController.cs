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
        Console.WriteLine(novoMembroDTO.IdEquipe);
        MembroEquipe novoMembro = new()
        {
            IdEquipe = novoMembroDTO.IdEquipe,   
            Nome = novoMembroDTO.Nome,
            Email = novoMembroDTO.Email,
            Telefone = novoMembroDTO.Telefone,
            Posicao = (PosicaoEquipe) Enum.Parse(typeof(PosicaoEquipe),novoMembroDTO.Posicao, true) 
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
    public async Task<ActionResult<MembroEquipe>> GetAsync(int id)
    {
        var membroLocalizado = await _context.MembrosEquipe
                                        .FirstOrDefaultAsync(c => c.Id == id);

        if (membroLocalizado == null)
            return NotFound();

        return membroLocalizado;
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
    public async Task<IActionResult> UpdateAsync(int id, MembroEquipe membroAtualizado)
    {
        var membroLocalizado = await _context.MembrosEquipe
                                        .FirstOrDefaultAsync(d => d.Id == id);

        if (membroLocalizado == null)
            return NotFound();

        membroAtualizado.Id = membroLocalizado.Id;

        _context.MembrosEquipe.Update(membroAtualizado);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAsync), new { nome = membroAtualizado.Nome, id = membroAtualizado.Id }, membroAtualizado);
    }
}