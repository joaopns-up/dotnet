using System.ComponentModel.DataAnnotations;

namespace PrimeiraApi.Dtos;
public class CategoriaUpdateDto {   
    [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
    [MaxLength(ErrorMessage = "O nome da categoria pode ter no máximo 120 caracteres.")]
    public string Nome { get; set; } = string.Empty;
}
