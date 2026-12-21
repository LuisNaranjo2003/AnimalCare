
using System.ComponentModel.DataAnnotations;

namespace AnimalCare.API.Models
{
    public class Cita
    {
        [Key]
        public int CitaID { get; set; }

        [Required]
        public int MascotaID { get; set; }

        [Required]
        public int VeterinarioID { get; set; }

        [Required]
        public DateTime FechaHora { get; set; }

        [Required]
        [MaxLength(200)]
        public string Motivo { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Estado { get; set; } = "Pendiente";

        public string? Observaciones { get; set; }

        public Mascota? Mascota { get; set; }

        public Veterinario? Veterinario { get; set; }
    }
}
