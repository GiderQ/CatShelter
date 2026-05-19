using CatShelter.Data;
using CatShelter.Enums;
using CatShelter.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatShelter.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VolunteersController : ControllerBase
{
    private readonly CatShelterDbContext _context;

    public VolunteersController(CatShelterDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Volunteer>>> GetAll(
        [FromQuery] VolunteerStatus? status)
    {
        var query = _context.Volunteers.AsQueryable();

        if (status.HasValue)
            query = query.Where(v => v.Status == status.Value);

        return await query.OrderBy(v => v.LastName).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Volunteer>> GetById(int id)
    {
        var volunteer = await _context.Volunteers
            .Include(v => v.CareSchedules)
                .ThenInclude(cs => cs.Cat)
            .FirstOrDefaultAsync(v => v.Id == id);

        return volunteer is null ? NotFound() : Ok(volunteer);
    }

    [HttpPost]
    public async Task<ActionResult<Volunteer>> Register(Volunteer volunteer)
    {
        var exists = await _context.Volunteers
            .AnyAsync(v => v.Email == volunteer.Email);
        if (exists)
            return BadRequest("Волонтер з таким email вже зареєстрований");

        volunteer.Status = VolunteerStatus.Pending;
        volunteer.RegisteredAt = DateTime.UtcNow;

        _context.Volunteers.Add(volunteer);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = volunteer.Id }, volunteer);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Volunteer volunteer)
    {
        if (id != volunteer.Id) return BadRequest();
        _context.Entry(volunteer).State = EntityState.Modified;

        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Volunteers.Any(v => v.Id == id)) return NotFound();
            throw;
        }

        return NoContent();
    }

    [HttpPatch("{id}/approve")]
    public async Task<IActionResult> Approve(int id)
    {
        var volunteer = await _context.Volunteers.FindAsync(id);
        if (volunteer is null) return NotFound();

        volunteer.Status = VolunteerStatus.Active;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPatch("{id}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var volunteer = await _context.Volunteers.FindAsync(id);
        if (volunteer is null) return NotFound();

        volunteer.Status = VolunteerStatus.Inactive;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var volunteer = await _context.Volunteers.FindAsync(id);
        if (volunteer is null) return NotFound();

        _context.Volunteers.Remove(volunteer);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
