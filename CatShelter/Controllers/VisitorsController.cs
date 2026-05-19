using CatShelter.Data;
using CatShelter.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatShelter.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VisitorsController : ControllerBase
{
    private readonly CatShelterDbContext _context;

    public VisitorsController(CatShelterDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Visitor>>> GetAll(
        [FromQuery] bool? verified)
    {
        var query = _context.Visitors.AsQueryable();

        if (verified.HasValue)
            query = query.Where(v => v.IsVerified == verified.Value);

        return await query.OrderBy(v => v.LastName).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Visitor>> GetById(int id)
    {
        var visitor = await _context.Visitors
            .Include(v => v.AdoptionRequests).ThenInclude(a => a.Cat)
            .Include(v => v.Visits)
            .Include(v => v.Donations)
            .FirstOrDefaultAsync(v => v.Id == id);

        return visitor is null ? NotFound() : Ok(visitor);
    }

    [HttpPost]
    public async Task<ActionResult<Visitor>> Register(Visitor visitor)
    {
        var exists = await _context.Visitors.AnyAsync(v => v.Email == visitor.Email);
        if (exists)
            return BadRequest("Відвідувач з таким email вже існує");

        visitor.IsVerified = false;
        visitor.RegisteredAt = DateTime.UtcNow;

        _context.Visitors.Add(visitor);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = visitor.Id }, visitor);
    }

    [HttpPatch("{id}/verify")]
    public async Task<IActionResult> Verify(int id)
    {
        var visitor = await _context.Visitors.FindAsync(id);
        if (visitor is null) return NotFound();

        visitor.IsVerified = true;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Visitor visitor)
    {
        if (id != visitor.Id) return BadRequest();
        _context.Entry(visitor).State = EntityState.Modified;

        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Visitors.Any(v => v.Id == id)) return NotFound();
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var visitor = await _context.Visitors.FindAsync(id);
        if (visitor is null) return NotFound();

        _context.Visitors.Remove(visitor);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
