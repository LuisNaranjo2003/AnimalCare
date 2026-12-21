
using AnimalCare.API.Data;
using AnimalCare.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AnimalCare.API.Services
{
    public class MascotaService
    {
        private readonly AnimalCareContext _context;

        public MascotaService(AnimalCareContext context)
        {
            _context = context;
        }

        public async Task<List<Mascota>> ObtenerTodos()
        {
            return await _context.Mascotas
                .Include(m => m.Cliente)
                .ToListAsync();
        }

        public async Task<Mascota?> ObtenerPorId(int id)
        {
            return await _context.Mascotas
                .Include(m => m.Cliente)
                .Include(m => m.Citas)
                .FirstOrDefaultAsync(m => m.MascotaID == id);
        }

        public async Task<Mascota> Agregar(Mascota nuevaMascota)
        {
            _context.Mascotas.Add(nuevaMascota);
            await _context.SaveChangesAsync();

            return nuevaMascota;
        }

        public async Task<bool> Actualizar(int id, Mascota mascotaActualizada)
        {
            var mascota = await _context.Mascotas
                .FirstOrDefaultAsync(m => m.MascotaID == id);

            if (mascota == null)
                return false;

            mascota.ClienteID = mascotaActualizada.ClienteID;
            mascota.Nombre = mascotaActualizada.Nombre;
            mascota.Especie = mascotaActualizada.Especie;
            mascota.Raza = mascotaActualizada.Raza;
            mascota.Sexo = mascotaActualizada.Sexo;
            mascota.FechaNacimiento = mascotaActualizada.FechaNacimiento;
            mascota.Peso = mascotaActualizada.Peso;
            mascota.Observaciones = mascotaActualizada.Observaciones;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Eliminar(int id)
        {
            var mascota = await _context.Mascotas
                .FirstOrDefaultAsync(m => m.MascotaID == id);

            if (mascota == null)
                return false;

            _context.Mascotas.Remove(mascota);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
