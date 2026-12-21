
using AnimalCare.API.Data;
using AnimalCare.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AnimalCare.API.Services
{
    public class VeterinarioService
    {
        private readonly AnimalCareContext _context;

        public VeterinarioService(AnimalCareContext context)
        {
            _context = context;
        }

        public async Task<List<Veterinario>> ObtenerTodos()
        {
            return await _context.Veterinarios.ToListAsync();
        }

        public async Task<Veterinario?> ObtenerPorId(int id)
        {
            return await _context.Veterinarios
                .Include(v => v.Citas)
                .FirstOrDefaultAsync(v => v.VeterinarioID == id);
        }

        public async Task<Veterinario> Agregar(Veterinario nuevoVeterinario)
        {
            _context.Veterinarios.Add(nuevoVeterinario);
            await _context.SaveChangesAsync();

            return nuevoVeterinario;
        }

        public async Task<bool> Actualizar(int id, Veterinario veterinarioActualizado)
        {
            var veterinario = await _context.Veterinarios
                .FirstOrDefaultAsync(v => v.VeterinarioID == id);

            if (veterinario == null)
                return false;

            veterinario.Nombres = veterinarioActualizado.Nombres;
            veterinario.Apellidos = veterinarioActualizado.Apellidos;
            veterinario.Cedula = veterinarioActualizado.Cedula;
            veterinario.Telefono = veterinarioActualizado.Telefono;
            veterinario.Correo = veterinarioActualizado.Correo;
            veterinario.Especialidad = veterinarioActualizado.Especialidad;
            veterinario.Estado = veterinarioActualizado.Estado;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Eliminar(int id)
        {
            var veterinario = await _context.Veterinarios
                .FirstOrDefaultAsync(v => v.VeterinarioID == id);

            if (veterinario == null)
                return false;

            _context.Veterinarios.Remove(veterinario);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
