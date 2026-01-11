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
    public async Task<ActionResult<ObjetivoMigracaoRetornoDTO>> GetAsync(int id)
    {

        var objetivo = await _context.ObjetivosMigracao
                                        .FirstOrDefaultAsync(c => c.Id == id);

        if (objetivo == null)
            return NotFound();

        ObjetivoMigracaoRetornoDTO ObjetivoMigracaoDTO = new()
        {
            Id = objetivo.Id,

            ProjetoMigracaoId = objetivo.ProjetoMigracaoId,

            Titulo = objetivo.Titulo,

            Descricao = objetivo.Descricao,

            Tipo = objetivo.Tipo.ToString(),

            Prioridade = objetivo.Prioridade.ToString(),

            Status = objetivo.Status.ToString() 
        };

        return ObjetivoMigracaoDTO;
    }


    [HttpPost]
    public async Task<IActionResult> Post(ObjetivoMigracaoCadastroEnvioDTO novoObjetivoDTO)
    {

        ObjetivoMigracao novoObjetivo = new()
        {
            ProjetoMigracaoId = novoObjetivoDTO.ProjetoMigracaoId,

            Titulo = novoObjetivoDTO.Titulo,

            Descricao = novoObjetivoDTO.Descricao,

            Tipo = (ObjetivoTipo)Enum.Parse(typeof(ObjetivoTipo), novoObjetivoDTO.Tipo, true),

            Prioridade = (ObjetivoPrioridade)Enum.Parse(typeof(ObjetivoPrioridade), novoObjetivoDTO.Prioridade, true),

            Status = (ObjetivoStatus)Enum.Parse(typeof(ObjetivoStatus), novoObjetivoDTO.Status, true)
        };

        await _context.ObjetivosMigracao.AddAsync(novoObjetivo);
        await _context.SaveChangesAsync();
        return CreatedAtAction("Get", new { id = novoObjetivo.Id }, novoObjetivo);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var objetivo = await _context.ObjetivosMigracao
                                        .FirstOrDefaultAsync(d => d.Id == id);

        if (objetivo == null)
            return NotFound();

        _context.ObjetivosMigracao.Remove(objetivo);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ObjetivoMigracaoAtualizacaoEnvioDTO objetivoAtualizadoDto)
    {

        var objetivo = await _context.ObjetivosMigracao
                                        .FirstOrDefaultAsync(d => d.Id == id);

        if (objetivo == null)
            return NotFound();

        objetivo.Titulo = objetivoAtualizadoDto.Titulo;
        objetivo.Descricao = objetivoAtualizadoDto.Descricao;
        objetivo.Tipo = (ObjetivoTipo)Enum.Parse(typeof(ObjetivoTipo), objetivoAtualizadoDto.Tipo, true);
        objetivo.Prioridade = (ObjetivoPrioridade)Enum.Parse(typeof(ObjetivoPrioridade), objetivoAtualizadoDto.Prioridade, true);
        objetivo.Status = (ObjetivoStatus)Enum.Parse(typeof(ObjetivoStatus), objetivoAtualizadoDto.Status, true);


        _context.ObjetivosMigracao.Update(objetivo);
        await _context.SaveChangesAsync();

        return CreatedAtAction("Get", new { id = objetivo.Id }, objetivo);
    }
}
