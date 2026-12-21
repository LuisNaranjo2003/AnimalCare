
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AnimalCare.API.Models
{
    public class Mascota
    {
        [Key]
        public int MascotaID { get; set; }

        [Required]
        public int ClienteID { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Especie { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Raza { get; set; }

        [Required]
        [MaxLength(20)]
        public string Sexo { get; set; } = string.Empty;

        public DateTime? FechaNacimiento { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        public decimal? Peso { get; set; }

        public string? Observaciones { get; set; }

        public Cliente? Cliente { get; set; }

        public ICollection<Cita> Citas { get; set; } = new List<Cita>();
    }
}
