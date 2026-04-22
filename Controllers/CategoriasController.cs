using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeiraApi.Data;
using PrimeiraApi.Models;
using PrimeiraApi.Dtos;
using Microsoft.AspNetCore.Authorization;

namespace PrimeiraApi.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase {
    private readonly AppDbContext _context;

    public CategoriasController(AppDbContext context) {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaDto>>> GetAllAsync() {
        var categorias = await _context.Categorias
            .AsNoTracking()
            .ToListAsync();

        var result = categorias.Select(c => new CategoriaDto {
            Id = c.Id,
            Nome = c.Nome
        });

        return Ok(result);
    }

    [HttpGet("{id:int}", Name = "GetCategoriaById")]
    public async Task<ActionResult<CategoriaDto>> GetByIdAsync(int id) {
        var categoria = await _context.Categorias
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (categoria is null)
            return NotFound();

        var result = new CategoriaDto {
            Id = categoria.Id,
            Nome = categoria.Nome
        };

        return Ok(result);
    }

    [HttpGet("{id:int}/produtos")]
    public async Task<ActionResult<CategoriaComProdutosDTO>> GetCategoriaComProdutosAsync(int id) {
        var categoria = await _context.Categorias
            .Include(c => c.Produtos)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (categoria is null)
            return NotFound();

        var result = new CategoriaComProdutosDTO {
            Id = categoria.Id,
            Nome = categoria.Nome,
            Produtos = categoria.Produtos.Select(p => new ProdutoDto {
                Id = p.Id,
                Nome = p.Nome,
                Preco = p.Preco
            }).ToList()
        };

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<CategoriaDto>> CreateAsync(CategoriaCreateDto dto) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var categoria = new Categoria {
            Nome = dto.Nome
        };

        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();

        var result = new CategoriaDto {
            Id = categoria.Id,
            Nome = categoria.Nome
        };

        return CreatedAtRoute("GetCategoriaById", new { id = categoria.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, CategoriaUpdateDto dto) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var categoria = await _context.Categorias.FindAsync(id);

        if (categoria is null)
            return NotFound();

        categoria.Nome = dto.Nome;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id) {
        var categoria = await _context.Categorias.FindAsync(id);

        if (categoria is null)
            return NotFound();

        _context.Categorias.Remove(categoria);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}