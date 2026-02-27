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
    public class OrdersController : ControllerBase
    {
        private readonly OrderingDbContext _context;
        private readonly HttpClient _client;
        private readonly HttpClient _inventoryClient;

        //public OrdersController(OrderingDbContext context, HttpClient client)
        //{
        //    _context = context;
        //    _client = client;
        //}

        public OrdersController(OrderingDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _inventoryClient = httpClientFactory.CreateClient("InventoryService");
        }

        // GET: api/Orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            return await _context.Orders.ToListAsync();
        }

        // GET: api/Orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            return order;
        }

        // PUT: api/Orders/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrder(int id, Order order)
        {
            if (id != order.OrderId)
            {
                return BadRequest();
            }

            _context.Entry(order).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrderExists(id))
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

        // POST: api/Orders
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        //[HttpPost]
        //public async Task<ActionResult<Order>> PostOrder(Order order)
        //{
        //    using (HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5086") })
        //    {

        //        // We are calling Toy Service to check the quantity of the toy i.e. API to API call.
        //        // It simply means we are calling Toy Service API from Ordering Service API.
        //        // We are using HttpClient class to make the API call.
        //        var response = await client.GetAsync("api/toys/" + order.Tid);
        //        if (!response.IsSuccessStatusCode)
        //            return BadRequest(response.Content.ReadAsStringAsync());


        //        Toy? toy = await response.Content.ReadFromJsonAsync<Toy>();

        //        if (toy!.Quantity > 0)
        //        {
        //            _context.Orders.Add(order);

        //            await _context.SaveChangesAsync();

        //            return CreatedAtAction("GetOrder", new { id = order.OrderId }, order);
        //        }
        //        else
        //        {
        //            return BadRequest("Error!");
        //        }
        //    }
        //}

        // POST: api/Orders
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Order>> PostOrder(Order order)
        {
            // Dependency Injection of HttpClient is done in Program.cs file.
            // _client.BaseAddress = new Uri("http://localhost:5086");
            // When we use named http client then we don't need to set BaseAddress here.

            // We are calling Toy Service to check the quantity of the toy i.e. API to API call.
            // It simply means we are calling Toy Service API from Ordering Service API.
            // We are using HttpClient class to make the API call.
            //Now here we are using _inventoryClient which is created using IHttpClientFactory.
            var response = await _inventoryClient.GetAsync("api/toys/" + order.Tid);
                if (!response.IsSuccessStatusCode)
                    return BadRequest(response.Content.ReadAsStringAsync());


                Toy? toy = await response.Content.ReadFromJsonAsync<Toy>();

                if (toy!.Quantity > 0)
                {
                    _context.Orders.Add(order);

                    await _context.SaveChangesAsync();

                    return CreatedAtAction("GetOrder", new { id = order.OrderId }, order);
                }
                else
                {
                    return BadRequest("Error!");
                }
            
        }

        // DELETE: api/Orders/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.OrderId == id);
        }
    }
}
public class Toy
{
    public int Tid { get; set; }
    public string? TName { get; set; }
    public int? Quantity { get; set; }
    public double? PricePerUnit { get; set; }
}