namespace PrimeiraApi.Dtos;
public class CategoriaComProdutosDTO {
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public List<ProdutoDto> Produtos { get; set; } = new();
}
