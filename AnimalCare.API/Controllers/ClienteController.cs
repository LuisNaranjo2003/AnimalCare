
using AnimalCare.API.Data;
using AnimalCare.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimalCare.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly AnimalCareContext _context;

        public ClienteController(AnimalCareContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var clientes = await _context.Clientes.ToListAsync();

            return Ok(clientes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.ClienteID == id);

            if (cliente == null)
            {
                return NotFound();
            }

            return Ok(cliente);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Cliente nuevoCliente)
        {
            if (string.IsNullOrWhiteSpace(nuevoCliente.Nombres))
            {
                return BadRequest("Los nombres del cliente son obligatorios");
            }

            if (string.IsNullOrWhiteSpace(nuevoCliente.Apellidos))
            {
                return BadRequest("Los apellidos del cliente son obligatorios");
            }

            if (string.IsNullOrWhiteSpace(nuevoCliente.Cedula))
            {
                return BadRequest("La cédula del cliente es obligatoria");
            }

            _context.Clientes.Add(nuevoCliente);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevoCliente.ClienteID },
                nuevoCliente
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Cliente clienteActualizado)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(clienteActualizado.Nombres))
            {
                return BadRequest("Los nombres del cliente son obligatorios");
            }

            if (string.IsNullOrWhiteSpace(clienteActualizado.Apellidos))
            {
                return BadRequest("Los apellidos del cliente son obligatorios");
            }

            if (string.IsNullOrWhiteSpace(clienteActualizado.Cedula))
            {
                return BadRequest("La cédula del cliente es obligatoria");
            }

            cliente.Nombres = clienteActualizado.Nombres;
            cliente.Apellidos = clienteActualizado.Apellidos;
            cliente.Cedula = clienteActualizado.Cedula;
            cliente.Telefono = clienteActualizado.Telefono;
            cliente.Correo = clienteActualizado.Correo;
            cliente.Direccion = clienteActualizado.Direccion;

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Cliente actualizado correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            _context.Clientes.Remove(cliente);

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Cliente eliminado correctamente" });
        }
    }
}
