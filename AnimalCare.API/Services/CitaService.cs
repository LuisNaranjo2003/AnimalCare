
using AnimalCare.API.Data;
using AnimalCare.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AnimalCare.API.Services
{
    public class CitaService
    {
        private readonly AnimalCareContext _context;

        public CitaService(AnimalCareContext context)
        {
            _context = context;
        }

        public async Task<List<Cita>> ObtenerTodos()
        {
            return await _context.Citas
                .Include(c => c.Mascota)
                .Include(c => c.Veterinario)
                .ToListAsync();
        }

        public async Task<Cita?> ObtenerPorId(int id)
        {
            return await _context.Citas
                .Include(c => c.Mascota)
                .Include(c => c.Veterinario)
                .FirstOrDefaultAsync(c => c.CitaID == id);
        }

        public async Task<Cita> Agregar(Cita nuevaCita)
        {
            _context.Citas.Add(nuevaCita);
            await _context.SaveChangesAsync();

            return nuevaCita;
        }

        public async Task<bool> Actualizar(int id, Cita citaActualizada)
        {
            var cita = await _context.Citas
                .FirstOrDefaultAsync(c => c.CitaID == id);

            if (cita == null)
                return false;

            cita.MascotaID = citaActualizada.MascotaID;
            cita.VeterinarioID = citaActualizada.VeterinarioID;
            cita.FechaHora = citaActualizada.FechaHora;
            cita.Motivo = citaActualizada.Motivo;
            cita.Estado = citaActualizada.Estado;
            cita.Observaciones = citaActualizada.Observaciones;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Eliminar(int id)
        {
            var cita = await _context.Citas
                .FirstOrDefaultAsync(c => c.CitaID == id);

            if (cita == null)
                return false;

            _context.Citas.Remove(cita);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
