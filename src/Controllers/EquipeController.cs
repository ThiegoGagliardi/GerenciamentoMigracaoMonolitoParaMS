using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

using GerenciamentoMigracaoMonolitoParaMS.src.Data;
using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;
using GerenciamentoMigracaoMonolitoParaMS.src.DTO;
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
    public async Task<ActionResult<EquipeRetornoDTO>> GetAsync(int id)
    {

        var equipeLocalizado = await _context.Equipes
                                            .Include(e => e.Membros)
                                            .Include(e => e.MicroservicosSobResponsabilidade)
                                            .FirstOrDefaultAsync(c => c.Id == id);

        if (equipeLocalizado == null)
            return NotFound();

        EquipeRetornoDTO equipeDTO = new()
        {
            Id = equipeLocalizado.Id,
            ProjetoMigracaoId = equipeLocalizado.ProjetoMigracaoId,
            Nome = equipeLocalizado.Nome,
            Descricao = equipeLocalizado.Descricao,
            LiderEquipe = equipeLocalizado.LiderEquipe
        };

        foreach (var m in equipeLocalizado.MicroservicosSobResponsabilidade )
        {
            equipeDTO.MicrosservicosIds.Add(m.Id.ToString());
        };

        foreach (var m in equipeLocalizado.Membros)
        {
            equipeDTO.MembrosIds.Add(m.Id.ToString());
        };        

        return equipeDTO;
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

        equipeLocalizado.Nome = equipeAtualizada.Nome;
        equipeLocalizado.Descricao = equipeAtualizada.Descricao;
        equipeLocalizado.LiderEquipe = equipeAtualizada.LiderEquipe;

        _context.Equipes.Update(equipeLocalizado);
        await _context.SaveChangesAsync();

        return CreatedAtAction("Get", new { id = equipeLocalizado.Id }, equipeLocalizado);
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
