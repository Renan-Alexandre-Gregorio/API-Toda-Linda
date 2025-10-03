using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_Produtos.Data;
using API_Produtos.Models;
using API_Produtos.Models.ViewModels;
using API_Produtos.Models.InputModels;
using API_TodaLinda.DTOs;

namespace API_Produtos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly Context _context;

        public ClientesController(Context context)
        {
            _context = context;
        }

        // GET: api/Clientes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClienteDTO_2>>> GetClientes()
        {
            var cliente = await _context.Clientes.ToListAsync();

            return Ok(cliente);
        }

        // GET: api/Clientes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> GetCliente(Guid id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            return cliente;
        }

        // PUT: api/Clientes/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCliente(Guid id, ClienteInputModel input)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) 
                return NotFound();

            cliente.NomeCliente = input.NomeCliente;
            cliente.Cpf = input.Cpf;
            cliente.Email = input.Email;
            cliente.Telefone = input.Telefone;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // POST: api/Clientes
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Cliente>> PostCliente( [FromBody] ClienteInputModel input)
        {
            var cliente = new Cliente
            {
                ClienteId = Guid.NewGuid(),
                NomeCliente = input.NomeCliente,
                Cpf = input.Cpf,
                Email = input.Email,
                Telefone = input.Telefone,
            };

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCliente", new { id = cliente.ClienteId }, cliente);
        }

        // DELETE: api/Clientes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCliente(Guid id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ClienteExists(Guid id)
        {
            return _context.Clientes.Any(e => e.ClienteId == id);
        }
    }
}
