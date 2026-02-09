using IPAM.Infrastructure.Data;
using IPAM.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IPAM.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SectionsController : ControllerBase
{
    private readonly AppDbContext _context;

    public SectionsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/sections
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Section>>> GetSections()
    {
        var sections = await _context.Sections.AsNoTracking().ToListAsync();
        return Ok(sections);
    }

    // GET: api/sections/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Section>> GetSection(Guid id)
    {
        var section = await _context.Sections.FindAsync(id);

        if (section == null)
        {
            return NotFound();
        }

        return Ok(section);
    }

    // POST: api/sections
    [HttpPost]
    public async Task<ActionResult<Section>> CreateSection(CreateSectionDto createSectionDto)
    {
        var section = new Section
        {
            Name = createSectionDto.Name,
            Description = createSectionDto.Description
        };

        _context.Sections.Add(section);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetSection), new { id = section.Id }, section);
    }
}

// DTO to separate API model from Core entity
public record CreateSectionDto(string Name, string? Description);
