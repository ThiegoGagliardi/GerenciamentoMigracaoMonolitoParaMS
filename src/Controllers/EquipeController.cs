using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

using GerenciamentoMigracaoMonolitoParaMS.src.Data;
using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace GerenciamentoMigracaoMonolitoParaMS.src.Controllers;

[ApiController]
[Route("[controller]")]
public class EquipeController : ControllerBase
{
    private MigracaoMonolitoParaMSDBContext _context;

    public EquipeController(MigracaoMonolitoParaMSDBContext context)
    {
        this._context = context;        
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<Equipe>> GetAsync(int id)
    {

        var equipeLocalizado = await _context.Equipes
                                        .FirstOrDefaultAsync(c => c.Id == id);

        if (equipeLocalizado == null)        
            return NotFound();

        return equipeLocalizado; 
    }

    [HttpGet]
    public async Task<ActionResult<List<Equipe>>> GetAsync([FromQuery] int? pagina, 
                                                           [FromQuery] int? quantidade)
    {

        pagina = pagina ?? 1;
        quantidade = quantidade ?? 10;

         var equipes = await this._context.Equipes
                                  .Skip(((int)pagina - 1) * (int)quantidade)
                                  .Take((int)quantidade)
                                  .ToListAsync();

        return equipes;
    }    

    [HttpPost]
    public async Task<IActionResult> PostAsync(Equipe novaEquipe)
    {
        await _context.Equipes.AddAsync(novaEquipe);
        await _context.SaveChangesAsync();
        return CreatedAtAction("Get", new { id = novaEquipe.Id }, novaEquipe);
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, Equipe equipeAtualizada)
    {

        var equipeLocalizado = await _context.Equipes
                                        .FirstOrDefaultAsync(d => d.Id == id);

        if (equipeLocalizado == null)
            return NotFound();

        equipeAtualizada.Id = equipeLocalizado.Id;

        _context.Equipes.Update(equipeAtualizada);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAsync), new { nome = equipeAtualizada.Nome, id = equipeAtualizada.Id }, equipeAtualizada);
    }

    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {

        var equipeLocalizado = await _context.Equipes
                                        .FirstOrDefaultAsync(d => d.Id == id);

        if (equipeLocalizado == null)
            return NotFound();

        _context.Equipes.Remove(equipeLocalizado);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
