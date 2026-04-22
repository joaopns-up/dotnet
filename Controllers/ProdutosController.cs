using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeiraApi.Data;
using PrimeiraApi.Models;
using PrimeiraApi.Dtos;

namespace PrimeiraApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase {
    private readonly AppDbContext _context;

    public ProdutosController(AppDbContext context) {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProdutoDto>>> GetAllAsync() {
        var produtos = await _context.Produtos
            .Include(p => p.Categorias)
            .AsNoTracking()
            .ToListAsync();

        var result = produtos.Select(p => new ProdutoDto {
            Id = p.Id,
            Nome = p.Nome,
            Preco = p.Preco,
            Categorias = p.Categorias
                .Select(c => new CategoriaDto { Id = c.Id, Nome = c.Nome })
                .ToList()
        });

        return Ok(result);
    }

    [HttpGet("{id:int}", Name = "GetProdutoById")]
    public async Task<ActionResult<ProdutoDto>> GetByIdAsync(int id) {
        var produto = await _context.Produtos
            .Include(p => p.Categorias)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (produto is null) return NotFound();

        var result = new ProdutoDto {
            Id = produto.Id,
            Nome = produto.Nome,
            Preco = produto.Preco,
            Categorias = produto.Categorias
                .Select(c => new CategoriaDto { Id = c.Id, Nome = c.Nome })
                .ToList()
        };

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ProdutoDto>> CreateAsync(ProdutoCreateDto dto) {
        var categorias = await _context.Categorias
            .Where(c => dto.CategoriaIds.Contains(c.Id))
            .ToListAsync();

        var produto = new Produto {
            Nome = dto.Nome,
            Preco = dto.Preco,
            Categorias = categorias
        };

        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();

        return CreatedAtRoute("GetProdutoById", new { id = produto.Id }, new { id = produto.Id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, ProdutoUpdateDto dto) {
        var produto = await _context.Produtos
            .Include(p => p.Categorias)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (produto is null) return NotFound();

        produto.Nome = dto.Nome;
        produto.Preco = dto.Preco;

        var categorias = await _context.Categorias
            .Where(c => dto.CategoriaIds.Contains(c.Id))
            .ToListAsync();

        produto.Categorias = categorias;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id) {
        var produto = await _context.Produtos.FindAsync(id);

        if (produto is null) return NotFound();

        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();

        return NoContent(); 
    }
}