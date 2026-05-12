using CatShelter.Data;
using CatShelter.Enums;
using CatShelter.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatShelter.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatsController : ControllerBase
{
    private readonly CatShelterDbContext _context;

    public CatsController(CatShelterDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cat>>> GetAll(
        [FromQuery] CatStatus? status,
        [FromQuery] Gender? gender)
    {
        var query = _context.Cats.AsQueryable();

        if (status.HasValue)
            query = query.Where(c => c.Status == status.Value);
        if (gender.HasValue)
            query = query.Where(c => c.Gender == gender.Value);

        return await query.OrderBy(c => c.Name).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Cat>> GetById(int id)
    {
        var cat = await _context.Cats
            .Include(c => c.MedicalRecords)
            .Include(c => c.AdoptionRequests)
            .FirstOrDefaultAsync(c => c.Id == id);

        return cat is null ? NotFound() : Ok(cat);
    }

    [HttpPost]
    public async Task<ActionResult<Cat>> Create(Cat cat)
    {
        cat.ArrivedAt = DateTime.UtcNow;
        _context.Cats.Add(cat);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = cat.Id }, cat);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Cat cat)
    {
        if (id != cat.Id) return BadRequest();
        _context.Entry(cat).State = EntityState.Modified;

        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Cats.Any(c => c.Id == id)) return NotFound();
            throw;
        }

        return NoContent();
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] CatStatus status)
    {
        var cat = await _context.Cats.FindAsync(id);
        if (cat is null) return NotFound();

        cat.Status = status;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Archive(int id)
    {
        var cat = await _context.Cats.FindAsync(id);
        if (cat is null) return NotFound();

        cat.Status = CatStatus.Archived;
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
