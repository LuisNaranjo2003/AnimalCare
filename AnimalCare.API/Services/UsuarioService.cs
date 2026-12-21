
using AnimalCare.API.Data;
using AnimalCare.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AnimalCare.API.Services
{
    public class UsuarioService
    {
        private readonly AnimalCareContext _context;

        public UsuarioService(AnimalCareContext context)
        {
            _context = context;
        }

        public async Task<List<Usuario>> ObtenerTodos()
        {
            return await _context.Usuarios
                .Select(u => new Usuario
                {
                    UsuarioID = u.UsuarioID,
                    NombreUsuario = u.NombreUsuario,
                    Correo = u.Correo,
                    Rol = u.Rol,
                    Estado = u.Estado,
                    FechaRegistro = u.FechaRegistro
                })
                .ToListAsync();
        }

        public async Task<Usuario?> ObtenerPorId(int id)
        {
            return await _context.Usuarios
                .Where(u => u.UsuarioID == id)
                .Select(u => new Usuario
                {
                    UsuarioID = u.UsuarioID,
                    NombreUsuario = u.NombreUsuario,
                    Correo = u.Correo,
                    Rol = u.Rol,
                    Estado = u.Estado,
                    FechaRegistro = u.FechaRegistro
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Usuario> Agregar(Usuario nuevoUsuario)
        {
            _context.Usuarios.Add(nuevoUsuario);
            await _context.SaveChangesAsync();

            nuevoUsuario.PasswordHash = string.Empty;

            return nuevoUsuario;
        }

        public async Task<bool> Actualizar(int id, Usuario usuarioActualizado)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.UsuarioID == id);

            if (usuario == null)
                return false;

            usuario.NombreUsuario = usuarioActualizado.NombreUsuario;
            usuario.Correo = usuarioActualizado.Correo;
            usuario.Rol = usuarioActualizado.Rol;
            usuario.Estado = usuarioActualizado.Estado;

            if (!string.IsNullOrWhiteSpace(usuarioActualizado.PasswordHash))
            {
                usuario.PasswordHash = usuarioActualizado.PasswordHash;
            }

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Eliminar(int id)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.UsuarioID == id);

            if (usuario == null)
                return false;

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
