using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

using GerenciamentoMigracaoMonolitoParaMS.src.Data;
using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;
using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;
using GerenciamentoMigracaoMonolitoParaMS.src.DTO;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Controllers;

[ApiController]
[Route("[controller]")]
public class ProjetosController : ControllerBase
{
    private MigracaoMonolitoParaMSDBContext _context;

    public ProjetosController(MigracaoMonolitoParaMSDBContext context)
    {
        this._context = context;
    }

    [HttpPost]
    public async Task<IActionResult> PostAsync([FromBody] ProjetoMigracaoCadastroEnvioDTO novoProjetoDTO)
    {        
        ProjetoMigracao novoProjeto = new()
        {
            Nome = novoProjetoDTO.Nome,
            Descricao = novoProjetoDTO.Descricao,
            Responsavel = novoProjetoDTO.Responsavel,
            OrcamentoPrevisto = novoProjetoDTO.OrcamentoPrevisto,
            DataInicio = novoProjetoDTO.DataInicio,
            DataFimPrevisto = novoProjetoDTO.DataFimPrevisto,
            JustificativaNegocio = novoProjetoDTO.JustificativaNegocio,
            TecnologiasBackEnd = novoProjetoDTO.TecnologiasBackend,
            TecnologiasFrontEnd = novoProjetoDTO.TecnologiasFrontend,
            Status = (StatusProjeto)Enum.Parse(typeof(StatusProjeto), novoProjetoDTO.Status, true)
        };

        await _context.ProjetosMigracao.AddAsync(novoProjeto);
        await _context.SaveChangesAsync();
        return CreatedAtAction("Get", new { id = novoProjeto.Id }, novoProjeto);
    }    

    [HttpGet]
    public async Task<ActionResult<List<ProjetoMigracaoRetornoDTO>>> GetAsync([FromQuery] int? pagina, 
                                                                              [FromQuery] int? quantidade)
    {        
        pagina = pagina ?? 1;
        quantidade = quantidade ?? 10;

         var projetos = await this._context.ProjetosMigracao
                                  .Skip(((int)pagina - 1) * (int)quantidade)
                                  .Take((int)quantidade)
                                  .ToListAsync();

        List<ProjetoMigracaoRetornoDTO> projetosDTO = new();

        foreach (var p in projetos)
        {
            ProjetoMigracaoRetornoDTO projetoDTO = new()
            {
                Id = p.Id,

                Nome = p.Nome,

                Descricao = p.Descricao,

                Responsavel = p.Responsavel,

                OrcamentoPrevisto = p.OrcamentoPrevisto,

                OrcamentoGasto = p.OrcamentoGasto,

                DataInicio = p.DataInicio,

                DataFimPrevisto = p.DataFimPrevisto,

                DataFimEfetiva = p.DataFimEfetiva,

                JustificativaNegocio = p.JustificativaNegocio,

                TecnologiasBackend =  p.TecnologiasBackEnd,

                TecnologiasFrontend = p.TecnologiasFrontEnd,

                Status = p.Status.ToString()
            };

            projetosDTO.Add(projetoDTO);
        };        

        return projetosDTO;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProjetoMigracaoRetornoDTO>> GetAsync(int id)
    {
        var projetoLocalizado = await _context.ProjetosMigracao
                                        .Include(p => p.DominiosNegocios)
                                        .Include(p => p.Microservicos)
                                        .Include(p => p.Metricas)
                                        .Include(p => p.Objetivos)
                                        .Include(p => p.Equipes)
                                        .Include(p => p.Etapas)
                                        .FirstOrDefaultAsync(c => c.Id == id);

        if (projetoLocalizado == null)        
            return NotFound();

        ProjetoMigracaoRetornoDTO projetoDTO = new()
        {
            Id = projetoLocalizado.Id,

            Nome = projetoLocalizado.Nome,

            Descricao = projetoLocalizado.Descricao,

            Responsavel = projetoLocalizado.Responsavel,

            OrcamentoPrevisto = projetoLocalizado.OrcamentoPrevisto,

            OrcamentoGasto = projetoLocalizado.OrcamentoGasto,

            DataInicio = projetoLocalizado.DataInicio,

            DataFimPrevisto = projetoLocalizado.DataFimPrevisto,

            DataFimEfetiva = projetoLocalizado.DataFimEfetiva,

            JustificativaNegocio = projetoLocalizado.JustificativaNegocio,

            TecnologiasBackend = projetoLocalizado.TecnologiasBackEnd,

            TecnologiasFrontend = projetoLocalizado.TecnologiasFrontEnd,

            Status = projetoLocalizado.Status.ToString()
        };
         
        foreach (var d in projetoLocalizado.DominiosNegocios)
        {
            projetoDTO.DominiosIds.Add(d.Id.ToString());
        }

        foreach (var d in projetoLocalizado.Objetivos)
        {
            projetoDTO.ObjetivosIds.Add(d.Id.ToString());
        }

        foreach (var d in projetoLocalizado.Microservicos)
        {
            projetoDTO.MicroservicosIds.Add(d.Id.ToString());
        }
       
        foreach (var d in projetoLocalizado.Metricas)
        {
            projetoDTO.MetricasIds.Add(d.Id.ToString());             
        }

        foreach (var d in projetoLocalizado.Equipes)
        {
            projetoDTO.EquipesEnvolvidasIds.Add(d.Id.ToString());
        }
        
        foreach (var e in projetoLocalizado.Etapas)
        {        
            projetoDTO.EtapasIds.Add(e.Id.ToString());
        }                                               

        return projetoDTO;       
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
       
        var projetoLocalizado = await _context.ProjetosMigracao
                                        .FirstOrDefaultAsync(c => c.Id == id);

        if (projetoLocalizado == null)
            return NotFound();

        _context.ProjetosMigracao.Remove(projetoLocalizado);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateAsync(int id, [FromBody] ProjetoMigracao projeto)
    {
        var projetoLocalizado = await _context.ProjetosMigracao.FirstOrDefaultAsync(c => c.Id == id);

        if (projetoLocalizado == null)
            return NotFound();

        projeto.Id = projetoLocalizado.Id;

        _context.ProjetosMigracao.Update(projeto);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAsync), new { nome = projeto.Nome, id = projeto.Id }, projeto);
    }    
}
