using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

using GerenciamentoMigracaoMonolitoParaMS.src.Data;
using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Controllers;

[ApiController]
[Route("[controller]")]
public class MetricasController : ControllerBase
{
    private MigracaoMonolitoParaMSDBContext _context;

    public MetricasController(MigracaoMonolitoParaMSDBContext context)
    {
        this._context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Metricas>>> GetAsync([FromQuery] int? pagina, 
                                                                  [FromQuery] int? quantidade)
    {
        pagina = pagina ?? 1;
        quantidade = quantidade ?? 10;

         var metricas = await this._context.Metricas
                                  .Skip(((int)pagina - 1) * (int)quantidade)
                                  .Take((int)quantidade)
                                  .ToListAsync();

        return metricas;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Metricas>> GetAsync(int id)
    {
        var metrica = await _context.Metricas
                                        .FirstOrDefaultAsync(c => c.Id == id);

        if (metrica == null)        
            return NotFound();

        return metrica; 
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, Metricas metricaAtualizada)
    {
        var metrica = await _context.MembrosEquipe
                                        .FirstOrDefaultAsync(d => d.Id == id);

        if (metrica == null)
            return NotFound();

        metricaAtualizada.Id = metrica.Id;

        _context.Metricas.Update(metricaAtualizada);
        await _context.SaveChangesAsync();

        return CreatedAtAction("Get", new { id = metricaAtualizada.Id }, metricaAtualizada);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var metrica = await _context.Metricas
                                        .FirstOrDefaultAsync(d => d.Id == id);

        if (metrica == null)
            return NotFound();

        _context.Metricas.Remove(metrica);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost]
    public async Task<IActionResult> Post(Metricas novaMetrica)
    {
        await _context.Metricas.AddAsync(novaMetrica);
        await _context.SaveChangesAsync();
        return CreatedAtAction("Get", new { id = novaMetrica.Id }, novaMetrica);
    }
}