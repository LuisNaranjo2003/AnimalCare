
using AnimalCare.API.Data;
using AnimalCare.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimalCare.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CitaController : ControllerBase
    {
        private readonly AnimalCareContext _context;

        public CitaController(AnimalCareContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var citas = await _context.Citas
                .Include(c => c.Mascota)
                .Include(c => c.Veterinario)
                .ToListAsync();

            return Ok(citas);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cita = await _context.Citas
                .Include(c => c.Mascota)
                .Include(c => c.Veterinario)
                .FirstOrDefaultAsync(c => c.CitaID == id);

            if (cita == null)
            {
                return NotFound();
            }

            return Ok(cita);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Cita nuevaCita)
        {
            if (nuevaCita.MascotaID <= 0)
            {
                return BadRequest("Debe seleccionar una mascota válida");
            }

            if (nuevaCita.VeterinarioID <= 0)
            {
                return BadRequest("Debe seleccionar un veterinario válido");
            }

            if (string.IsNullOrWhiteSpace(nuevaCita.Motivo))
            {
                return BadRequest("El motivo de la cita es obligatorio");
            }

            if (nuevaCita.FechaHora == default)
            {
                return BadRequest("La fecha y hora de la cita son obligatorias");
            }

            if (!new[] { "Pendiente", "Confirmada", "Atendida", "Cancelada" }
                .Contains(nuevaCita.Estado))
            {
                return BadRequest("El estado de la cita no es válido");
            }

            bool mascotaExiste = await _context.Mascotas
                .AnyAsync(m => m.MascotaID == nuevaCita.MascotaID);

            if (!mascotaExiste)
            {
                return BadRequest("La mascota seleccionada no existe");
            }

            bool veterinarioExiste = await _context.Veterinarios
                .AnyAsync(v => v.VeterinarioID == nuevaCita.VeterinarioID);

            if (!veterinarioExiste)
            {
                return BadRequest("El veterinario seleccionado no existe");
            }

            nuevaCita.Mascota = null;
            nuevaCita.Veterinario = null;

            _context.Citas.Add(nuevaCita);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevaCita.CitaID },
                nuevaCita
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Cita citaActualizada)
        {
            var cita = await _context.Citas.FindAsync(id);

            if (cita == null)
            {
                return NotFound();
            }

            if (citaActualizada.MascotaID <= 0 ||
                citaActualizada.VeterinarioID <= 0)
            {
                return BadRequest("Debe seleccionar una mascota y un veterinario válidos");
            }

            if (string.IsNullOrWhiteSpace(citaActualizada.Motivo))
            {
                return BadRequest("El motivo de la cita es obligatorio");
            }

            if (citaActualizada.FechaHora == default)
            {
                return BadRequest("La fecha y hora son obligatorias");
            }

            if (!new[] { "Pendiente", "Confirmada", "Atendida", "Cancelada" }
                .Contains(citaActualizada.Estado))
            {
                return BadRequest("El estado de la cita no es válido");
            }

            bool mascotaExiste = await _context.Mascotas
                .AnyAsync(m => m.MascotaID == citaActualizada.MascotaID);

            bool veterinarioExiste = await _context.Veterinarios
                .AnyAsync(v => v.VeterinarioID == citaActualizada.VeterinarioID);

            if (!mascotaExiste || !veterinarioExiste)
            {
                return BadRequest("La mascota o el veterinario seleccionado no existe");
            }

            cita.MascotaID = citaActualizada.MascotaID;
            cita.VeterinarioID = citaActualizada.VeterinarioID;
            cita.FechaHora = citaActualizada.FechaHora;
            cita.Motivo = citaActualizada.Motivo;
            cita.Estado = citaActualizada.Estado;
            cita.Observaciones = citaActualizada.Observaciones;

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Cita actualizada correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var cita = await _context.Citas.FindAsync(id);

            if (cita == null)
            {
                return NotFound();
            }

            _context.Citas.Remove(cita);

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Cita eliminada correctamente" });
        }
    }
}
