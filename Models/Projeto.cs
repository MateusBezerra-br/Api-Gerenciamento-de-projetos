using System.ComponentModel.DataAnnotations;

namespace ExoApi.Models
{
    public class Projeto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do projeto é obrigatório.")]
        [MaxLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(255, ErrorMessage = "A descrição deve ter no máximo 255 caracteres.")]
        public string? Descricao { get; set; }

        [MaxLength(50, ErrorMessage = "O status deve ter no máximo 50 caracteres.")]
        public string? Status { get; set; }
    }
}