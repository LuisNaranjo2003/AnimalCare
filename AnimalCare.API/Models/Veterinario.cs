
using System.ComponentModel.DataAnnotations;

namespace AnimalCare.API.Models
{
    public class Veterinario
    {
        [Key]
        public int VeterinarioID { get; set; }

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
        public string? Correo { get; set; }

        [Required]
        [MaxLength(100)]
        public string Especialidad { get; set; } = string.Empty;

        public bool Estado { get; set; } = true;

        public ICollection<Cita> Citas { get; set; } = new List<Cita>();
    }
}
