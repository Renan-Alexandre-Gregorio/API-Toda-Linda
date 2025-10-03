using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_Produtos.Data;
using API_TodaLinda.Models;
using API_TodaLinda.DTOs;

namespace API_TodaLinda.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItensPedidosController : ControllerBase
    {
        private readonly Context _context;

        public ItensPedidosController(Context context)
        {
            _context = context;
        }

        // GET: api/ItensPedidos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ItemPedidosDTO>>> GetItensPedidos()
        {
            var itenspedidos = await _context.ItensPedidos.
                Select(p => new ItemPedidosDTO
            {
                PedidoId = p.PedidoId,
                ProdutoId = p.ProdutoId,
                ProdutoNome = p.Produto.Nome,
                Quantidade = p.Quantidade,
                ValorUnitario = p.ValorUnitario,
                
            })
                .ToListAsync();

            return Ok(itenspedidos);
        }

        // GET: api/ItensPedidos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ItensPedido>> GetItensPedido(Guid id)
        {
            var itensPedido = await _context.ItensPedidos.FindAsync(id);

            if (itensPedido == null)
            {
                return NotFound();
            }

            return itensPedido;
        }

        // PUT: api/ItensPedidos/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutItensPedido(Guid id, ItensPedido itensPedido)
        {
            if (id != itensPedido.ItensPedidoId)
            {
                return BadRequest();
            }

            _context.Entry(itensPedido).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ItensPedidoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/ItensPedidos
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ItemPedidosDTO>> PostItensPedido(ItemPedidosDTO itemPedidos)
        {
            var itenspedido = new ItensPedido
            {
                ItensPedidoId = Guid.NewGuid(),
                PedidoId = itemPedidos.PedidoId,
                ProdutoId = itemPedidos.ProdutoId,
                Quantidade = itemPedidos.Quantidade,
                ValorUnitario = itemPedidos.ValorUnitario,
            };

            _context.ItensPedidos.Add(itenspedido);
            await _context.SaveChangesAsync();


            return Created();
            // return CreatedAtAction("GetProduto", new { id = itenspedido.ItensPedidoId }, itenspedido);
        }

        // DELETE: api/ItensPedidos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItensPedido(Guid id)
        {
            var itensPedido = await _context.ItensPedidos.FindAsync(id);
            if (itensPedido == null)
            {
                return NotFound();
            }

            _context.ItensPedidos.Remove(itensPedido);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ItensPedidoExists(Guid id)
        {
            return _context.ItensPedidos.Any(e => e.ItensPedidoId == id);
        }
    }
}
