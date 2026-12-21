
using AnimalCare.API.Data;
using AnimalCare.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimalCare.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VeterinarioController : ControllerBase
    {
        private readonly AnimalCareContext _context;

        public VeterinarioController(AnimalCareContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var veterinarios = await _context.Veterinarios.ToListAsync();

            return Ok(veterinarios);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var veterinario = await _context.Veterinarios
                .FirstOrDefaultAsync(v => v.VeterinarioID == id);

            if (veterinario == null)
            {
                return NotFound();
            }

            return Ok(veterinario);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Veterinario nuevoVeterinario)
        {
            if (string.IsNullOrWhiteSpace(nuevoVeterinario.Nombres))
            {
                return BadRequest("Los nombres son obligatorios");
            }

            if (string.IsNullOrWhiteSpace(nuevoVeterinario.Apellidos))
            {
                return BadRequest("Los apellidos son obligatorios");
            }

            if (string.IsNullOrWhiteSpace(nuevoVeterinario.Cedula))
            {
                return BadRequest("La cédula es obligatoria");
            }

            if (nuevoVeterinario.Cedula.Length != 10)
            {
                return BadRequest("La cédula debe tener 10 dígitos");
            }

            if (string.IsNullOrWhiteSpace(nuevoVeterinario.Especialidad))
            {
                return BadRequest("La especialidad es obligatoria");
            }

            bool cedulaExiste = await _context.Veterinarios
                .AnyAsync(v => v.Cedula == nuevoVeterinario.Cedula);

            if (cedulaExiste)
            {
                return BadRequest("Ya existe un veterinario con esa cédula");
            }

            _context.Veterinarios.Add(nuevoVeterinario);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevoVeterinario.VeterinarioID },
                nuevoVeterinario
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Veterinario veterinarioActualizado)
        {
            var veterinario = await _context.Veterinarios.FindAsync(id);

            if (veterinario == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(veterinarioActualizado.Nombres) ||
                string.IsNullOrWhiteSpace(veterinarioActualizado.Apellidos) ||
                string.IsNullOrWhiteSpace(veterinarioActualizado.Cedula) ||
                string.IsNullOrWhiteSpace(veterinarioActualizado.Especialidad))
            {
                return BadRequest("Todos los campos obligatorios deben completarse");
            }

            if (veterinarioActualizado.Cedula.Length != 10)
            {
                return BadRequest("La cédula debe tener 10 dígitos");
            }

            bool cedulaExiste = await _context.Veterinarios
                .AnyAsync(v => v.Cedula == veterinarioActualizado.Cedula
                            && v.VeterinarioID != id);

            if (cedulaExiste)
            {
                return BadRequest("La cédula ya pertenece a otro veterinario");
            }

            veterinario.Nombres = veterinarioActualizado.Nombres;
            veterinario.Apellidos = veterinarioActualizado.Apellidos;
            veterinario.Cedula = veterinarioActualizado.Cedula;
            veterinario.Telefono = veterinarioActualizado.Telefono;
            veterinario.Correo = veterinarioActualizado.Correo;
            veterinario.Especialidad = veterinarioActualizado.Especialidad;
            veterinario.Estado = veterinarioActualizado.Estado;

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Veterinario actualizado correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var veterinario = await _context.Veterinarios.FindAsync(id);

            if (veterinario == null)
            {
                return NotFound();
            }

            _context.Veterinarios.Remove(veterinario);

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Veterinario eliminado correctamente" });
        }
    }
}
