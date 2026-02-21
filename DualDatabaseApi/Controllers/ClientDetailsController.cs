using DualDatabaseApi.Data;
using DualDatabaseApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DualDatabaseApi.Controllers;

/// <summary>
/// CRUD endpoints for ClientDetails in the MSSQL "Core" database.
/// </summary>
[ApiController]
[Route("api/core/[controller]")]
[Produces("application/json")]
public class ClientDetailsController : ControllerBase
{
    private readonly CoreDbContext _context;

    public ClientDetailsController(CoreDbContext context)
    {
        _context = context;
    }

    // GET: api/core/clientdetails
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientDetail>>> GetClientDetails()
    {
        return await _context.ClientDetails.ToListAsync();
    }

    // GET: api/core/clientdetails/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ClientDetail>> GetClientDetail(int id)
    {
        var detail = await _context.ClientDetails.FindAsync(id);
        if (detail == null)
            return NotFound();

        return detail;
    }

    // GET: api/core/clientdetails/byclient/5
    [HttpGet("byclient/{clientId}")]
    public async Task<ActionResult<ClientDetail>> GetClientDetailByClientId(int clientId)
    {
        var detail = await _context.ClientDetails
            .FirstOrDefaultAsync(d => d.ClientId == clientId);

        if (detail == null)
            return NotFound();

        return detail;
    }

    // POST: api/core/clientdetails
    [HttpPost]
    public async Task<ActionResult<ClientDetail>> CreateClientDetail(ClientDetail detail)
    {
        detail.CreatedAt = DateTime.UtcNow;
        _context.ClientDetails.Add(detail);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetClientDetail), new { id = detail.Id }, detail);
    }

    // PUT: api/core/clientdetails/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateClientDetail(int id, ClientDetail detail)
    {
        if (id != detail.Id)
            return BadRequest();

        detail.UpdatedAt = DateTime.UtcNow;
        _context.Entry(detail).State = EntityState.Modified;
        _context.Entry(detail).Property(x => x.CreatedAt).IsModified = false;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.ClientDetails.AnyAsync(e => e.Id == id))
                return NotFound();
            throw;
        }

        return NoContent();
    }

    // DELETE: api/core/clientdetails/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClientDetail(int id)
    {
        var detail = await _context.ClientDetails.FindAsync(id);
        if (detail == null)
            return NotFound();

        _context.ClientDetails.Remove(detail);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
