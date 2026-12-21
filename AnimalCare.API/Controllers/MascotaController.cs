
using AnimalCare.API.Data;
using AnimalCare.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimalCare.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MascotaController : ControllerBase
    {
        private readonly AnimalCareContext _context;

        public MascotaController(AnimalCareContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var mascotas = await _context.Mascotas
                .Include(m => m.Cliente)
                .ToListAsync();

            return Ok(mascotas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var mascota = await _context.Mascotas
                .Include(m => m.Cliente)
                .FirstOrDefaultAsync(m => m.MascotaID == id);

            if (mascota == null)
            {
                return NotFound();
            }

            return Ok(mascota);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Mascota nuevaMascota)
        {
            if (nuevaMascota.ClienteID <= 0)
            {
                return BadRequest("Debe seleccionar un cliente válido");
            }

            if (string.IsNullOrWhiteSpace(nuevaMascota.Nombre))
            {
                return BadRequest("El nombre de la mascota es obligatorio");
            }

            if (string.IsNullOrWhiteSpace(nuevaMascota.Especie))
            {
                return BadRequest("La especie de la mascota es obligatoria");
            }

            if (nuevaMascota.Sexo != "Macho" && nuevaMascota.Sexo != "Hembra")
            {
                return BadRequest("El sexo debe ser Macho o Hembra");
            }

            if (nuevaMascota.Peso.HasValue && nuevaMascota.Peso <= 0)
            {
                return BadRequest("El peso debe ser mayor que cero");
            }

            bool clienteExiste = await _context.Clientes
                .AnyAsync(c => c.ClienteID == nuevaMascota.ClienteID);

            if (!clienteExiste)
            {
                return BadRequest("El cliente seleccionado no existe");
            }

            nuevaMascota.Cliente = null;

            _context.Mascotas.Add(nuevaMascota);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevaMascota.MascotaID },
                nuevaMascota
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Mascota mascotaActualizada)
        {
            var mascota = await _context.Mascotas.FindAsync(id);

            if (mascota == null)
            {
                return NotFound();
            }

            if (mascotaActualizada.ClienteID <= 0)
            {
                return BadRequest("Debe seleccionar un cliente válido");
            }

            if (string.IsNullOrWhiteSpace(mascotaActualizada.Nombre))
            {
                return BadRequest("El nombre de la mascota es obligatorio");
            }

            if (string.IsNullOrWhiteSpace(mascotaActualizada.Especie))
            {
                return BadRequest("La especie de la mascota es obligatoria");
            }

            if (mascotaActualizada.Sexo != "Macho" &&
                mascotaActualizada.Sexo != "Hembra")
            {
                return BadRequest("El sexo debe ser Macho o Hembra");
            }

            if (mascotaActualizada.Peso.HasValue &&
                mascotaActualizada.Peso <= 0)
            {
                return BadRequest("El peso debe ser mayor que cero");
            }

            bool clienteExiste = await _context.Clientes
                .AnyAsync(c => c.ClienteID == mascotaActualizada.ClienteID);

            if (!clienteExiste)
            {
                return BadRequest("El cliente seleccionado no existe");
            }

            mascota.ClienteID = mascotaActualizada.ClienteID;
            mascota.Nombre = mascotaActualizada.Nombre;
            mascota.Especie = mascotaActualizada.Especie;
            mascota.Raza = mascotaActualizada.Raza;
            mascota.Sexo = mascotaActualizada.Sexo;
            mascota.FechaNacimiento = mascotaActualizada.FechaNacimiento;
            mascota.Peso = mascotaActualizada.Peso;
            mascota.Observaciones = mascotaActualizada.Observaciones;

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Mascota actualizada correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var mascota = await _context.Mascotas.FindAsync(id);

            if (mascota == null)
            {
                return NotFound();
            }

            _context.Mascotas.Remove(mascota);

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Mascota eliminada correctamente" });
        }
    }
}
