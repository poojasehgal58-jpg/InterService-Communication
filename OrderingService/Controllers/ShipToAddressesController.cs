using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderingService.Data;
using OrderingService.Entities;

namespace OrderingService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShipToAddressesController : ControllerBase
    {
        private readonly OrderingDbContext _context;

        public ShipToAddressesController(OrderingDbContext context)
        {
            _context = context;
        }

        // GET: api/ShipToAddresses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShipToAddress>>> GetShipToAddresses()
        {
            return await _context.ShipToAddresses.ToListAsync();
        }

        // GET: api/ShipToAddresses/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ShipToAddress>> GetShipToAddress(int id)
        {
            var shipToAddress = await _context.ShipToAddresses.FindAsync(id);

            if (shipToAddress == null)
            {
                return NotFound();
            }

            return shipToAddress;
        }

        // PUT: api/ShipToAddresses/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutShipToAddress(int id, ShipToAddress shipToAddress)
        {
            if (id != shipToAddress.Aid)
            {
                return BadRequest();
            }

            _context.Entry(shipToAddress).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ShipToAddressExists(id))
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

        // POST: api/ShipToAddresses
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ShipToAddress>> PostShipToAddress(ShipToAddress shipToAddress)
        {
            _context.ShipToAddresses.Add(shipToAddress);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetShipToAddress", new { id = shipToAddress.Aid }, shipToAddress);
        }

        // DELETE: api/ShipToAddresses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShipToAddress(int id)
        {
            var shipToAddress = await _context.ShipToAddresses.FindAsync(id);
            if (shipToAddress == null)
            {
                return NotFound();
            }

            _context.ShipToAddresses.Remove(shipToAddress);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ShipToAddressExists(int id)
        {
            return _context.ShipToAddresses.Any(e => e.Aid == id);
        }
    }
}
