using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

using GerenciamentoMigracaoMonolitoParaMS.src.Data;
using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Enum;
using GerenciamentoMigracaoMonolitoParaMS.src.Domain.Entities;
using GerenciamentoMigracaoMonolitoParaMS.src.DTO;

namespace GerenciamentoMigracaoMonolitoParaMS.src.Controllers;

[ApiController]
[Route("[controller]")] 
public class DominioNegocioController : ControllerBase
{
    private MigracaoMonolitoParaMSDBContext _context;

    public DominioNegocioController(MigracaoMonolitoParaMSDBContext context)
    {
        this._context = context;        
    }


    [HttpPost]
    public async Task<IActionResult> Post(DominioNegocioCadastroEnvioDTO novoDominioDTO)
    {

        DominioNegocio novoDominio = new()
        {
            Nome = novoDominioDTO.Nome,
            ProjetoMigracaoId = novoDominioDTO.ProjetoMigracaoId,
            Descricao = novoDominioDTO.Descricao,
            ResponsavelDominio = novoDominioDTO.ResponsavelDominio,
            StatusMigracao  = (DominioStatusMigracao) Enum.Parse(typeof(DominioStatusMigracao),novoDominioDTO.StatusMigracao,true)
        };   
             
        await _context.DominiosNegocio.AddAsync(novoDominio);
        await _context.SaveChangesAsync();
        return CreatedAtAction("Get", new {  id = novoDominio.Id }, novoDominio);
    }


    [HttpGet]
    public async Task<ActionResult<List<DominioNegocio>>> GetAsync([FromQuery] int? pagina, 
                                                                   [FromQuery] int? quantidade)
    {
        pagina = pagina ?? 1;
        quantidade = quantidade ?? 10;

         var dominios = await this._context.DominiosNegocio
                                  .Skip(((int)pagina - 1) * (int)quantidade)
                                  .Take((int)quantidade)
                                  .ToListAsync();

        return dominios;
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<DominioNegocio>> Get(int id)
    {
 
        var dominioLocalizado = await _context.DominiosNegocio
                                        .FirstOrDefaultAsync(c => c.Id == id);

        if (dominioLocalizado == null)        
            return NotFound();

        return dominioLocalizado; 
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, DominioNegocio dominioAtualizado)
    {
        var dominioLocalizado = await _context.DominiosNegocio
                                        .FirstOrDefaultAsync(d => d.Id == id);

        if (dominioLocalizado == null)
            return NotFound();

        dominioAtualizado.Id = dominioLocalizado.Id;

        _context.DominiosNegocio.Update(dominioAtualizado);
        await _context.SaveChangesAsync();

        return CreatedAtAction("Get", new { id = dominioAtualizado.Id }, dominioAtualizado);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var dominioLocalizado = await _context.DominiosNegocio
                                        .FirstOrDefaultAsync(d => d.Id == id);

        if (dominioLocalizado == null)
            return NotFound();

        _context.DominiosNegocio.Remove(dominioLocalizado);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}