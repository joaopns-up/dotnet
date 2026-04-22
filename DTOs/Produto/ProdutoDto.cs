using PrimeiraApi.Dtos;
namespace PrimeiraApi.Dtos;

public class ProdutoDto {
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public List<CategoriaDto> Categorias { get; set; } = new();
}
