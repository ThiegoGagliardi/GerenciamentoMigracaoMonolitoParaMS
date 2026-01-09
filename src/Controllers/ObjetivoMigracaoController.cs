using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using GerenciamentoMigracaoMonolitoParaMS.src.Data;
using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;
using GerenciamentoMigracaoMonolitoParaMS.src.DTO;
using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Controllers;

[ApiController]
[Route("[controller]")]
public class ObjetivoMigracaoController : ControllerBase
{
    private MigracaoMonolitoParaMSDBContext _context;

    public ObjetivoMigracaoController(MigracaoMonolitoParaMSDBContext context)
    {
        this._context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<ObjetivoMigracao>>> GetAsync([FromQuery] int? pagina,
                                                                  [FromQuery] int? quantidade)
    {
        pagina = pagina ?? 1;
        quantidade = quantidade ?? 10;

        var objetivos = await this._context.ObjetivosMigracao
                                 .Skip(((int)pagina - 1) * (int)quantidade)
                                 .Take((int)quantidade)
                                 .ToListAsync();

        return objetivos;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ObjetivoMigracao>> GetAsync(int id)
    {

        var objetivo = await _context.ObjetivosMigracao
                                        .FirstOrDefaultAsync(c => c.Id == id);

        if (objetivo == null)
            return NotFound();

        return objetivo;
    }


    [HttpPost]
    public async Task<IActionResult> Post(ObjetivoMigracaoCadastroEnvioDTO novoObjetivoDTO)
    {

        ObjetivoMigracao novoObjetivo = new()
        {
            ProjetoMigracaoId = novoObjetivoDTO.ProjetoMigracaoId,

            Titulo = novoObjetivoDTO.Titulo,

            Descricao = novoObjetivoDTO.Descricao,            

            Tipo = (ObjetivoTipo)Enum.Parse(typeof(ObjetivoTipo), novoObjetivoDTO.Status, true),

            Prioridade = (ObjetivoPrioridade)Enum.Parse(typeof(ObjetivoPrioridade), novoObjetivoDTO.Status, true),

            Status = (ObjetivoStatus)Enum.Parse(typeof(ObjetivoStatus), novoObjetivoDTO.Status, true)
        };

        await _context.ObjetivosMigracao.AddAsync(novoObjetivo);
        await _context.SaveChangesAsync();
        return CreatedAtAction("Get", new { id = novoObjetivo.Id }, novoObjetivo);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var dominioLocalizado = await _context.ObjetivosMigracao
                                        .FirstOrDefaultAsync(d => d.Id == id);

        if (dominioLocalizado == null)
            return NotFound();

        _context.ObjetivosMigracao.Remove(dominioLocalizado);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ObjetivoMigracao objetivoAtualizado)
    {

        var objetivo = await _context.ObjetivosMigracao
                                        .FirstOrDefaultAsync(d => d.Id == id);

        if (objetivo == null)
            return NotFound();

        objetivoAtualizado.Id = objetivo.Id;

        _context.ObjetivosMigracao.Update(objetivoAtualizado);
        await _context.SaveChangesAsync();

        return CreatedAtAction("Get", new { id = objetivoAtualizado.Id }, objetivoAtualizado);
    }
}
