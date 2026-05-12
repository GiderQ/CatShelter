using CatShelter.Data;
using CatShelter.Enums;
using CatShelter.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatShelter.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdoptionRequestsController : ControllerBase
{
    private readonly CatShelterDbContext _context;

    public AdoptionRequestsController(CatShelterDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AdoptionRequest>>> GetAll(
        [FromQuery] AdoptionStatus? status)
    {
        var query = _context.AdoptionRequests
            .Include(a => a.Cat)
            .Include(a => a.Visitor)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(a => a.Status == status.Value);

        return await query.OrderByDescending(a => a.CreatedAt).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AdoptionRequest>> GetById(int id)
    {
        var request = await _context.AdoptionRequests
            .Include(a => a.Cat)
            .Include(a => a.Visitor)
            .FirstOrDefaultAsync(a => a.Id == id);

        return request is null ? NotFound() : Ok(request);
    }

    [HttpPost]
    public async Task<ActionResult<AdoptionRequest>> Create(AdoptionRequest request)
    {
        var cat = await _context.Cats.FindAsync(request.CatId);
        if (cat is null) return NotFound("Кота не знайдено");
        if (cat.Status != CatStatus.Available)
            return BadRequest("Цей кіт наразі недоступний для всиновлення");

        var exists = await _context.AdoptionRequests.AnyAsync(a =>
            a.CatId == request.CatId &&
            a.VisitorId == request.VisitorId &&
            a.Status == AdoptionStatus.Pending);
        if (exists)
            return BadRequest("У вас вже є активна заявка на цього кота");

        request.CreatedAt = DateTime.UtcNow;
        request.Status = AdoptionStatus.Pending;

        cat.Status = CatStatus.UnderReview;

        _context.AdoptionRequests.Add(request);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = request.Id }, request);
    }

    [HttpPatch("{id}/process")]
    public async Task<IActionResult> Process(
        int id,
        [FromQuery] AdoptionStatus decision,
        [FromQuery] string? comment)
    {
        var request = await _context.AdoptionRequests
            .Include(a => a.Cat)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (request is null) return NotFound();

        request.Status = decision;
        request.AdminComment = comment ?? string.Empty;
        request.ProcessedAt = DateTime.UtcNow;

        if (decision == AdoptionStatus.Approved)
            request.Cat.Status = CatStatus.Adopted;
        else if (decision == AdoptionStatus.Rejected)
            request.Cat.Status = CatStatus.Available;

        await _context.SaveChangesAsync();
        return NoContent();
    }
}
