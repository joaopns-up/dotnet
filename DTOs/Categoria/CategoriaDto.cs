using System.ComponentModel.DataAnnotations;
namespace PrimeiraApi.Dtos;
public class CategoriaDto {
    public int Id { get; set; }  
    public string Nome { get; set; } = string.Empty;
}
