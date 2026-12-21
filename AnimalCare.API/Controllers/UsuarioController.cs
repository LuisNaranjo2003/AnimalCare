
using AnimalCare.API.Data;
using AnimalCare.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimalCare.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly AnimalCareContext _context;

        public UsuarioController(AnimalCareContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var usuarios = await _context.Usuarios
                .Select(u => new
                {
                    u.UsuarioID,
                    u.NombreUsuario,
                    u.Correo,
                    u.Rol,
                    u.Estado,
                    u.FechaRegistro
                })
                .ToListAsync();

            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var usuario = await _context.Usuarios
                .Where(u => u.UsuarioID == id)
                .Select(u => new
                {
                    u.UsuarioID,
                    u.NombreUsuario,
                    u.Correo,
                    u.Rol,
                    u.Estado,
                    u.FechaRegistro
                })
                .FirstOrDefaultAsync();

            if (usuario == null)
            {
                return NotFound();
            }

            return Ok(usuario);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Usuario nuevoUsuario)
        {
            if (string.IsNullOrWhiteSpace(nuevoUsuario.NombreUsuario))
            {
                return BadRequest("El nombre de usuario es obligatorio");
            }

            if (string.IsNullOrWhiteSpace(nuevoUsuario.Correo))
            {
                return BadRequest("El correo es obligatorio");
            }

            if (string.IsNullOrWhiteSpace(nuevoUsuario.PasswordHash))
            {
                return BadRequest("La contraseña es obligatoria");
            }

            if (!new[] { "Administrador", "Veterinario", "Recepcionista" }
                .Contains(nuevoUsuario.Rol))
            {
                return BadRequest("El rol seleccionado no es válido");
            }

            bool nombreExiste = await _context.Usuarios
                .AnyAsync(u => u.NombreUsuario == nuevoUsuario.NombreUsuario);

            if (nombreExiste)
            {
                return BadRequest("El nombre de usuario ya está registrado");
            }

            bool correoExiste = await _context.Usuarios
                .AnyAsync(u => u.Correo == nuevoUsuario.Correo);

            if (correoExiste)
            {
                return BadRequest("El correo ya está registrado");
            }

            nuevoUsuario.FechaRegistro = DateTime.Now;

            _context.Usuarios.Add(nuevoUsuario);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevoUsuario.UsuarioID },
                new
                {
                    nuevoUsuario.UsuarioID,
                    nuevoUsuario.NombreUsuario,
                    nuevoUsuario.Correo,
                    nuevoUsuario.Rol,
                    nuevoUsuario.Estado,
                    nuevoUsuario.FechaRegistro
                }
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Usuario usuarioActualizado)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(usuarioActualizado.NombreUsuario))
            {
                return BadRequest("El nombre de usuario es obligatorio");
            }

            if (string.IsNullOrWhiteSpace(usuarioActualizado.Correo))
            {
                return BadRequest("El correo es obligatorio");
            }

            if (!new[] { "Administrador", "Veterinario", "Recepcionista" }
                .Contains(usuarioActualizado.Rol))
            {
                return BadRequest("El rol seleccionado no es válido");
            }

            bool nombreExiste = await _context.Usuarios
                .AnyAsync(u => u.NombreUsuario == usuarioActualizado.NombreUsuario
                            && u.UsuarioID != id);

            if (nombreExiste)
            {
                return BadRequest("El nombre de usuario ya está registrado");
            }

            bool correoExiste = await _context.Usuarios
                .AnyAsync(u => u.Correo == usuarioActualizado.Correo
                            && u.UsuarioID != id);

            if (correoExiste)
            {
                return BadRequest("El correo ya está registrado");
            }

            usuario.NombreUsuario = usuarioActualizado.NombreUsuario;
            usuario.Correo = usuarioActualizado.Correo;
            usuario.Rol = usuarioActualizado.Rol;
            usuario.Estado = usuarioActualizado.Estado;

            if (!string.IsNullOrWhiteSpace(usuarioActualizado.PasswordHash))
            {
                usuario.PasswordHash = usuarioActualizado.PasswordHash;
            }

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Usuario actualizado correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
            {
                return NotFound();
            }

            _context.Usuarios.Remove(usuario);

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Usuario eliminado correctamente" });
        }
    }
}
