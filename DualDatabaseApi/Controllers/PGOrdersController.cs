using DualDatabaseApi.Data;
using DualDatabaseApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DualDatabaseApi.Controllers;

/// <summary>
/// CRUD endpoints for Orders in the PostgreSQL "PGCore" database.
/// </summary>
[ApiController]
[Route("api/pgcore/orders")]
[Produces("application/json")]
public class PGOrdersController : ControllerBase
{
    private readonly PGCoreDbContext _context;

    public PGOrdersController(PGCoreDbContext context)
    {
        _context = context;
    }

    // GET: api/pgcore/orders
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
    {
        return await _context.Orders.ToListAsync();
    }

    // GET: api/pgcore/orders/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetOrder(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
            return NotFound();

        return order;
    }

    // GET: api/pgcore/orders/byclient/5
    [HttpGet("byclient/{clientId}")]
    public async Task<ActionResult<IEnumerable<Order>>> GetOrdersByClient(int clientId)
    {
        return await _context.Orders
            .Where(o => o.ClientId == clientId)
            .ToListAsync();
    }

    // POST: api/pgcore/orders
    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder(Order order)
    {
        order.OrderDate = DateTime.UtcNow;
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
    }

    // PUT: api/pgcore/orders/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOrder(int id, Order order)
    {
        if (id != order.Id)
            return BadRequest();

        order.UpdatedAt = DateTime.UtcNow;
        _context.Entry(order).State = EntityState.Modified;
        _context.Entry(order).Property(x => x.OrderDate).IsModified = false;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Orders.AnyAsync(e => e.Id == id))
                return NotFound();
            throw;
        }

        return NoContent();
    }

    // DELETE: api/pgcore/orders/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
            return NotFound();

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
