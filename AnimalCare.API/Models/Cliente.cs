
using System.ComponentModel.DataAnnotations;

namespace AnimalCare.API.Models
{
    public class Cliente
    {
        [Key]
        public int ClienteID { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombres { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Apellidos { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string Cedula { get; set; } = string.Empty;

        [MaxLength(15)]
        public string? Telefono { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        public string? Correo { get; set; }

        [MaxLength(200)]
        public string? Direccion { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public ICollection<Mascota> Mascotas { get; set; } = new List<Mascota>();
    }
}
