using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

using GerenciamentoMigracaoMonolitoParaMS.src.Data;
using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;
using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;
using GerenciamentoMigracaoMonolitoParaMS.src.DTO;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Controllers;

[ApiController]
[Route("[controller]")]
public class EtapaMigracaoController : ControllerBase
{
    private MigracaoMonolitoParaMSDBContext _context;

    public EtapaMigracaoController(MigracaoMonolitoParaMSDBContext context)
    {
        this._context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<EtapaMigracao>>> GetAsync([FromQuery] int? pagina, 
                                                                   [FromQuery] int? quantidade)
    {
        
        pagina = pagina ?? 1;
        quantidade = quantidade ?? 10;

         var etapas = await this._context.EtapasMigracao
                                  .Skip(((int)pagina - 1) * (int)quantidade)
                                  .Take((int)quantidade)
                                  .ToListAsync();

        return etapas;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EtapaMigracao>> GetAsync(int id)
    {
 
        var etapaLocalizado = await _context.EtapasMigracao
                                        .FirstOrDefaultAsync(c => c.Id == id);

        if (etapaLocalizado == null)        
            return NotFound();

        return etapaLocalizado; 
    }

    [HttpPost]
    public async Task<IActionResult> PostAsync(EtapaMigracaoCadastroEnvioDTO EtapaDTO)
    {
        EtapaMigracao novaEtapa = new()
        { 

            ProjetoMigracaoId = EtapaDTO.ProjetoMigracaoId,            
            NomeEtapa  = EtapaDTO.NomeEtapa,
            DataInicio  = EtapaDTO.DataInicio,
            DataFimPrevista = EtapaDTO.DataFimPrevista, 
                        
            Status = (EtapaStatus)Enum.Parse(typeof(EtapaStatus),EtapaDTO.Status,true),
            Observacoes = EtapaDTO.Observacoes
        };

        await _context.EtapasMigracao.AddAsync(novaEtapa);
        await _context.SaveChangesAsync();
        return CreatedAtAction("Get", new { id = novaEtapa.Id }, novaEtapa);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, EtapaMigracao etapaAtualizada)
    {
        var etapaLocalizado = await _context.EtapasMigracao
                                        .FirstOrDefaultAsync(d => d.Id == id);

        if (etapaLocalizado == null)
            return NotFound();

        etapaAtualizada.Id = etapaLocalizado.Id;

        _context.EtapasMigracao.Update(etapaAtualizada);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAsync), new { nome = etapaAtualizada.NomeEtapa, id = etapaAtualizada.Id }, etapaAtualizada);
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var etapaLocalizado = await _context.EtapasMigracao
                                        .FirstOrDefaultAsync(d => d.Id == id);

        if (etapaLocalizado == null)
            return NotFound();

        _context.EtapasMigracao.Remove(etapaLocalizado);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}