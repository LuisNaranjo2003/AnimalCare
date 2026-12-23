
using AnimalCare.API.Data;
using AnimalCare.API.DTOs;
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

        // ============================================
        // GET: api/Usuario
        // Obtener todos los usuarios
        // ============================================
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

        // ============================================
        // GET: api/Usuario/5
        // Obtener usuario por ID
        // ============================================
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
                return NotFound(new
                {
                    mensaje = "El usuario no existe."
                });
            }

            return Ok(usuario);
        }

        // ============================================
        // POST: api/Usuario
        // Crear usuario desde administración
        // ============================================
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Usuario nuevoUsuario)
        {
            if (string.IsNullOrWhiteSpace(nuevoUsuario.NombreUsuario) ||
                string.IsNullOrWhiteSpace(nuevoUsuario.Correo) ||
                string.IsNullOrWhiteSpace(nuevoUsuario.PasswordHash))
            {
                return BadRequest(new
                {
                    mensaje = "Todos los campos obligatorios deben completarse."
                });
            }

            nuevoUsuario.NombreUsuario = nuevoUsuario.NombreUsuario.Trim();
            nuevoUsuario.Correo = nuevoUsuario.Correo.Trim().ToLowerInvariant();

            bool nombreExiste = await _context.Usuarios
                .AnyAsync(u => u.NombreUsuario == nuevoUsuario.NombreUsuario);

            if (nombreExiste)
            {
                return BadRequest(new
                {
                    mensaje = "El nombre de usuario ya está registrado."
                });
            }

            bool correoExiste = await _context.Usuarios
                .AnyAsync(u => u.Correo == nuevoUsuario.Correo);

            if (correoExiste)
            {
                return BadRequest(new
                {
                    mensaje = "El correo electrónico ya está registrado."
                });
            }

            var rolesPermitidos = new[]
            {
                "Administrador",
                "Veterinario",
                "Recepcionista"
            };

            if (!rolesPermitidos.Contains(nuevoUsuario.Rol))
            {
                return BadRequest(new
                {
                    mensaje = "El rol seleccionado no es válido."
                });
            }

            // La contraseña recibida se cifra antes de guardarse.
            nuevoUsuario.PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(nuevoUsuario.PasswordHash);

            nuevoUsuario.FechaRegistro = DateTime.Now;

            _context.Usuarios.Add(nuevoUsuario);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevoUsuario.UsuarioID },
                new
                {
                    mensaje = "Usuario creado correctamente.",
                    usuarioID = nuevoUsuario.UsuarioID
                });
        }

        // ============================================
        // POST: api/Usuario/registro
        // Registro público de usuarios
        // ============================================
        [HttpPost("registro")]
        public async Task<IActionResult> Registrar(
            [FromBody] RegistroUsuarioDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NombreUsuario) ||
                string.IsNullOrWhiteSpace(dto.Correo) ||
                string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(new
                {
                    mensaje = "Todos los campos son obligatorios."
                });
            }

            string nombreUsuario = dto.NombreUsuario.Trim();
            string correo = dto.Correo.Trim().ToLowerInvariant();

            bool nombreExiste = await _context.Usuarios
                .AnyAsync(u => u.NombreUsuario == nombreUsuario);

            if (nombreExiste)
            {
                return BadRequest(new
                {
                    mensaje = "El nombre de usuario ya está registrado."
                });
            }

            bool correoExiste = await _context.Usuarios
                .AnyAsync(u => u.Correo == correo);

            if (correoExiste)
            {
                return BadRequest(new
                {
                    mensaje = "El correo electrónico ya está registrado."
                });
            }

            var nuevoUsuario = new Usuario
            {
                NombreUsuario = nombreUsuario,
                Correo = correo,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Rol = "Recepcionista",
                Estado = true,
                FechaRegistro = DateTime.Now
            };

            _context.Usuarios.Add(nuevoUsuario);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Tu cuenta ha sido creada correctamente."
            });
        }

        // ============================================
        // PUT: api/Usuario/5
        // Actualizar usuario
        // ============================================
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(
            int id,
            [FromBody] Usuario usuarioActualizado)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
            {
                return NotFound(new
                {
                    mensaje = "El usuario no existe."
                });
            }

            if (string.IsNullOrWhiteSpace(usuarioActualizado.NombreUsuario) ||
                string.IsNullOrWhiteSpace(usuarioActualizado.Correo))
            {
                return BadRequest(new
                {
                    mensaje = "El nombre de usuario y el correo son obligatorios."
                });
            }

            string nombreUsuario = usuarioActualizado.NombreUsuario.Trim();
            string correo = usuarioActualizado.Correo.Trim().ToLowerInvariant();

            bool nombreExiste = await _context.Usuarios
                .AnyAsync(u => u.NombreUsuario == nombreUsuario &&
                               u.UsuarioID != id);

            if (nombreExiste)
            {
                return BadRequest(new
                {
                    mensaje = "El nombre de usuario ya está registrado."
                });
            }

            bool correoExiste = await _context.Usuarios
                .AnyAsync(u => u.Correo == correo &&
                               u.UsuarioID != id);

            if (correoExiste)
            {
                return BadRequest(new
                {
                    mensaje = "El correo electrónico ya está registrado."
                });
            }

            var rolesPermitidos = new[]
            {
                "Administrador",
                "Veterinario",
                "Recepcionista"
            };

            if (!rolesPermitidos.Contains(usuarioActualizado.Rol))
            {
                return BadRequest(new
                {
                    mensaje = "El rol seleccionado no es válido."
                });
            }

            usuario.NombreUsuario = nombreUsuario;
            usuario.Correo = correo;
            usuario.Rol = usuarioActualizado.Rol;
            usuario.Estado = usuarioActualizado.Estado;

            // Solo se actualiza la contraseña si se proporciona una nueva.
            if (!string.IsNullOrWhiteSpace(usuarioActualizado.PasswordHash))
            {
                usuario.PasswordHash =
                    BCrypt.Net.BCrypt.HashPassword(
                        usuarioActualizado.PasswordHash);
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Usuario actualizado correctamente."
            });
        }

        // ============================================
        // DELETE: api/Usuario/5
        // Eliminar usuario
        // ============================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
            {
                return NotFound(new
                {
                    mensaje = "El usuario no existe."
                });
            }

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Usuario eliminado correctamente."
            });
        }
    }
}
