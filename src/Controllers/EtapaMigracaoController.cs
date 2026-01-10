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
    public async Task<ActionResult<EtapaMigracaoCadastroRetornoDTO>> GetAsync(int id)
    {

        var etapaLocalizado = await _context.EtapasMigracao
                                        .FirstOrDefaultAsync(c => c.Id == id);

        if (etapaLocalizado == null)
            return NotFound();

        EtapaMigracaoCadastroRetornoDTO etapaLocalizadoDTO = new()
        {
            Id        = etapaLocalizado.Id.ToString(), 
            NomeEtapa = etapaLocalizado.NomeEtapa,
            Observacoes = etapaLocalizado.Observacoes, 
            DataInicio = etapaLocalizado.DataInicio.ToString(),
            DataFimPrevista = etapaLocalizado.DataFimPrevista.ToString(),
            DataFimEfetiva = etapaLocalizado.DataFimEfetiva.ToString(),
            Status = etapaLocalizado.Status.ToString()
        };

        return etapaLocalizadoDTO;
    }

    [HttpPost]
    public async Task<IActionResult> PostAsync(EtapaMigracaoCadastroEnvioDTO EtapaDTO)
    {
        EtapaMigracao novaEtapa = new()
        {
            ProjetoMigracaoId = EtapaDTO.ProjetoMigracaoId,
            NomeEtapa = EtapaDTO.NomeEtapa,
            DataInicio = EtapaDTO.DataInicio,
            DataFimPrevista = EtapaDTO.DataFimPrevista,

            Status = (EtapaStatus)Enum.Parse(typeof(EtapaStatus), EtapaDTO.Status, true),
            Observacoes = EtapaDTO.Observacoes
        };

        await _context.EtapasMigracao.AddAsync(novaEtapa);
        await _context.SaveChangesAsync();
        return CreatedAtAction("Get", new { id = novaEtapa.Id }, novaEtapa);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, EtapaMigracaoAtualizacaoEnvioDTO etapaAtualizadaDTO)
    {
        var etapaLocalizado = await _context.EtapasMigracao
                                        .FirstOrDefaultAsync(d => d.Id == id);

        if (etapaLocalizado == null)
            return NotFound();

        etapaLocalizado.NomeEtapa = etapaAtualizadaDTO.NomeEtapa;        
        etapaLocalizado.Observacoes = etapaAtualizadaDTO.Observacoes;
        etapaLocalizado.DataInicio = etapaAtualizadaDTO.DataInicio;
        etapaLocalizado.DataFimPrevista = etapaAtualizadaDTO.DataFimPrevista;
        etapaLocalizado.DataFimEfetiva = etapaAtualizadaDTO.DataFimEfetiva;
        etapaLocalizado.Status = (EtapaStatus)Enum.Parse(typeof(EtapaStatus), etapaAtualizadaDTO.Status, true);
        etapaLocalizado.Observacoes = etapaAtualizadaDTO.Observacoes;    

        _context.EtapasMigracao.Update(etapaLocalizado);
        await _context.SaveChangesAsync();

        return CreatedAtAction("Get", new { id = etapaLocalizado.Id }, etapaLocalizado);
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