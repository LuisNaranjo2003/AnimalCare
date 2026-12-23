
using System.ComponentModel.DataAnnotations;

namespace AnimalCare.API.DTOs
{
    public class RegistroUsuarioDTO
    {
        [Required]
        [MinLength(4)]
        [MaxLength(50)]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Correo { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        [MaxLength(100)]
        public string Password { get; set; } = string.Empty;
    }
}
