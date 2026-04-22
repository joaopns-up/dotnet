namespace PrimeiraApi.Models;

public class Categoria{

    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    // N:N
    public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
}
