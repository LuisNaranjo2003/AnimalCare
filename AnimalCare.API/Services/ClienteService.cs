
using AnimalCare.API.Data;
using AnimalCare.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AnimalCare.API.Services
{
    public class ClienteService
    {
        private readonly AnimalCareContext _context;

        public ClienteService(AnimalCareContext context)
        {
            _context = context;
        }

        public async Task<List<Cliente>> ObtenerTodos()
        {
            return await _context.Clientes.ToListAsync();
        }

        public async Task<Cliente?> ObtenerPorId(int id)
        {
            return await _context.Clientes
                .FirstOrDefaultAsync(c => c.ClienteID == id);
        }

        public async Task<Cliente> Agregar(Cliente nuevoCliente)
        {
            _context.Clientes.Add(nuevoCliente);
            await _context.SaveChangesAsync();

            return nuevoCliente;
        }

        public async Task<bool> Actualizar(int id, Cliente clienteActualizado)
        {
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.ClienteID == id);

            if (cliente == null)
                return false;

            cliente.Nombres = clienteActualizado.Nombres;
            cliente.Apellidos = clienteActualizado.Apellidos;
            cliente.Cedula = clienteActualizado.Cedula;
            cliente.Telefono = clienteActualizado.Telefono;
            cliente.Correo = clienteActualizado.Correo;
            cliente.Direccion = clienteActualizado.Direccion;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Eliminar(int id)
        {
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.ClienteID == id);

            if (cliente == null)
                return false;

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
