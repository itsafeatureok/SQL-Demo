using DualDatabaseApi.Data;
using DualDatabaseApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DualDatabaseApi.Controllers;

/// <summary>
/// CRUD endpoints for Clients in the PostgreSQL "PGCore" database.
/// </summary>
[ApiController]
[Route("api/pgcore/clients")]
[Produces("application/json")]
public class PGClientsController : ControllerBase
{
    private readonly PGCoreDbContext _context;

    public PGClientsController(PGCoreDbContext context)
    {
        _context = context;
    }

    // GET: api/pgcore/clients
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Client>>> GetClients()
    {
        return await _context.Clients.ToListAsync();
    }

    // GET: api/pgcore/clients/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Client>> GetClient(int id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client == null)
            return NotFound();

        return client;
    }

    // POST: api/pgcore/clients
    [HttpPost]
    public async Task<ActionResult<Client>> CreateClient(Client client)
    {
        client.CreatedAt = DateTime.UtcNow;
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetClient), new { id = client.Id }, client);
    }

    // PUT: api/pgcore/clients/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateClient(int id, Client client)
    {
        if (id != client.Id)
            return BadRequest();

        client.UpdatedAt = DateTime.UtcNow;
        _context.Entry(client).State = EntityState.Modified;
        _context.Entry(client).Property(x => x.CreatedAt).IsModified = false;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Clients.AnyAsync(e => e.Id == id))
                return NotFound();
            throw;
        }

        return NoContent();
    }

    // DELETE: api/pgcore/clients/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClient(int id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client == null)
            return NotFound();

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
