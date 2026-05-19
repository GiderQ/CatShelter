using CatShelter.Data;
using CatShelter.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatShelter.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicalRecordsController : ControllerBase
{
    private readonly CatShelterDbContext _context;

    public MedicalRecordsController(CatShelterDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MedicalRecord>>> GetAll(
        [FromQuery] int? catId)
    {
        var query = _context.MedicalRecords
            .Include(m => m.Cat)
            .AsQueryable();

        if (catId.HasValue)
            query = query.Where(m => m.CatId == catId.Value);

        return await query.OrderByDescending(m => m.RecordedAt).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MedicalRecord>> GetById(int id)
    {
        var record = await _context.MedicalRecords
            .Include(m => m.Cat)
            .FirstOrDefaultAsync(m => m.Id == id);

        return record is null ? NotFound() : Ok(record);
    }

    [HttpPost]
    public async Task<ActionResult<MedicalRecord>> Create(MedicalRecord record)
    {
        var cat = await _context.Cats.FindAsync(record.CatId);
        if (cat is null) return NotFound("Кота не знайдено");

        record.RecordedAt = DateTime.UtcNow;
        _context.MedicalRecords.Add(record);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, MedicalRecord record)
    {
        if (id != record.Id) return BadRequest();
        _context.Entry(record).State = EntityState.Modified;

        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.MedicalRecords.Any(m => m.Id == id)) return NotFound();
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var record = await _context.MedicalRecords.FindAsync(id);
        if (record is null) return NotFound();

        _context.MedicalRecords.Remove(record);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
