using CatShelter.Data;
using CatShelter.Enums;
using CatShelter.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatShelter.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CareSchedulesController : ControllerBase
{
    private readonly CatShelterDbContext _context;

    public CareSchedulesController(CatShelterDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CareSchedule>>> GetAll(
        [FromQuery] int? catId,
        [FromQuery] int? volunteerId,
        [FromQuery] CareStatus? status)
    {
        var query = _context.CareSchedules
            .Include(cs => cs.Cat)
            .Include(cs => cs.Volunteer)
            .AsQueryable();

        if (catId.HasValue)
            query = query.Where(cs => cs.CatId == catId.Value);
        if (volunteerId.HasValue)
            query = query.Where(cs => cs.VolunteerId == volunteerId.Value);
        if (status.HasValue)
            query = query.Where(cs => cs.Status == status.Value);

        return await query.OrderBy(cs => cs.ScheduledAt).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CareSchedule>> GetById(int id)
    {
        var schedule = await _context.CareSchedules
            .Include(cs => cs.Cat)
            .Include(cs => cs.Volunteer)
            .FirstOrDefaultAsync(cs => cs.Id == id);

        return schedule is null ? NotFound() : Ok(schedule);
    }

    [HttpPost]
    public async Task<ActionResult<CareSchedule>> Create(CareSchedule schedule)
    {
        var volunteer = await _context.Volunteers.FindAsync(schedule.VolunteerId);
        if (volunteer is null) return NotFound("Волонтера не знайдено");
        if (volunteer.Status != VolunteerStatus.Active)
            return BadRequest("Волонтер ще не підтверджений адміністратором");

        var cat = await _context.Cats.FindAsync(schedule.CatId);
        if (cat is null) return NotFound("Кота не знайдено");
        if (cat.Status == CatStatus.Quarantine)
            return BadRequest("Цей кіт на карантині — запис неможливий");
        if (cat.Status == CatStatus.Adopted || cat.Status == CatStatus.Archived)
            return BadRequest("Цей кіт більше не в притулку");

        var conflict = await _context.CareSchedules.AnyAsync(cs =>
            cs.CatId == schedule.CatId &&
            cs.Status == CareStatus.Scheduled &&
            cs.ScheduledAt == schedule.ScheduledAt);
        if (conflict)
            return BadRequest("Цей слот вже зайнятий для даного кота");

        var volunteerConflict = await _context.CareSchedules.AnyAsync(cs =>
            cs.VolunteerId == schedule.VolunteerId &&
            cs.Status == CareStatus.Scheduled &&
            cs.ScheduledAt == schedule.ScheduledAt);
        if (volunteerConflict)
            return BadRequest("Волонтер вже має запис на цей час");

        schedule.Status = CareStatus.Scheduled;
        _context.CareSchedules.Add(schedule);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = schedule.Id }, schedule);
    }

    [HttpPatch("{id}/complete")]
    public async Task<IActionResult> Complete(int id, [FromBody] string? notes)
    {
        var schedule = await _context.CareSchedules.FindAsync(id);
        if (schedule is null) return NotFound();

        schedule.Status = CareStatus.Completed;
        if (notes is not null) schedule.Notes = notes;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPatch("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var schedule = await _context.CareSchedules.FindAsync(id);
        if (schedule is null) return NotFound();

        schedule.Status = CareStatus.Cancelled;
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
