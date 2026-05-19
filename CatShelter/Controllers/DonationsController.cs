using CatShelter.Data;
using CatShelter.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatShelter.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DonationsController : ControllerBase
{
    private readonly CatShelterDbContext _context;

    public DonationsController(CatShelterDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Donation>>> GetAll(
        [FromQuery] int? visitorId)
    {
        var query = _context.Donations
            .Include(d => d.Visitor)
            .AsQueryable();

        if (visitorId.HasValue)
            query = query.Where(d => d.VisitorId == visitorId.Value);

        return await query.OrderByDescending(d => d.DonatedAt).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Donation>> GetById(int id)
    {
        var donation = await _context.Donations
            .Include(d => d.Visitor)
            .FirstOrDefaultAsync(d => d.Id == id);

        return donation is null ? NotFound() : Ok(donation);
    }

    [HttpGet("stats")]
    public async Task<ActionResult<object>> GetStats()
    {
        var total = await _context.Donations.SumAsync(d => d.Amount);
        var count = await _context.Donations.CountAsync();
        var avg = count > 0 ? total / count : 0;

        return Ok(new
        {
            TotalAmount = total,
            TotalCount = count,
            AverageAmount = avg,
            Currency = "UAH"
        });
    }

    [HttpPost]
    public async Task<ActionResult<Donation>> Create(Donation donation)
    {
        if (donation.Amount <= 0)
            return BadRequest("Сума пожертви має бути більше нуля");

        var visitor = await _context.Visitors.FindAsync(donation.VisitorId);
        if (visitor is null) return NotFound("Відвідувача не знайдено");

        donation.DonatedAt = DateTime.UtcNow;
        _context.Donations.Add(donation);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = donation.Id }, donation);
    }
}
