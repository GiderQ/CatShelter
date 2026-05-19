using CatShelter.Data;
using CatShelter.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatShelter.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VisitsController : ControllerBase
{
    private readonly CatShelterDbContext _context;

    public VisitsController(CatShelterDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Visit>>> GetAll(
        [FromQuery] int? visitorId,
        [FromQuery] bool? confirmed)
    {
        var query = _context.Visits
            .Include(v => v.Visitor)
            .AsQueryable();

        if (visitorId.HasValue)
            query = query.Where(v => v.VisitorId == visitorId.Value);
        if (confirmed.HasValue)
            query = query.Where(v => v.IsConfirmed == confirmed.Value);

        return await query.OrderBy(v => v.ScheduledAt).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Visit>> GetById(int id)
    {
        var visit = await _context.Visits
            .Include(v => v.Visitor)
            .FirstOrDefaultAsync(v => v.Id == id);

        return visit is null ? NotFound() : Ok(visit);
    }

    [HttpPost]
    public async Task<ActionResult<Visit>> Create(Visit visit)
    {
        var visitor = await _context.Visitors.FindAsync(visit.VisitorId);
        if (visitor is null) return NotFound("Відвідувача не знайдено");
        if (!visitor.IsVerified)
            return BadRequest("Відвідувач не верифікований");

        if (visit.ScheduledAt <= DateTime.UtcNow)
            return BadRequest("Дата візиту має бути в майбутньому");

        visit.IsConfirmed = false;
        _context.Visits.Add(visit);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = visit.Id }, visit);
    }

    [HttpPatch("{id}/confirm")]
    public async Task<IActionResult> Confirm(int id)
    {
        var visit = await _context.Visits.FindAsync(id);
        if (visit is null) return NotFound();

        visit.IsConfirmed = true;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Cancel(int id)
    {
        var visit = await _context.Visits.FindAsync(id);
        if (visit is null) return NotFound();

        _context.Visits.Remove(visit);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
