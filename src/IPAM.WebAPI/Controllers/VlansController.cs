using IPAM.Infrastructure.Data;
using IPAM.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IPAM.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VlansController : ControllerBase
{
    private readonly AppDbContext _context;

    public VlansController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/vlans
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Vlan>>> GetVlans()
    {
        var vlans = await _context.Vlans.AsNoTracking().ToListAsync();
        return Ok(vlans);
    }

    // GET: api/vlans/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Vlan>> GetVlan(Guid id)
    {
        var vlan = await _context.Vlans.FindAsync(id);

        if (vlan == null)
        {
            return NotFound();
        }

        return Ok(vlan);
    }

    // POST: api/vlans
    [HttpPost]
    public async Task<ActionResult<Vlan>> CreateVlan(CreateVlanDto createVlanDto)
    {
        var vlan = new Vlan
        {
            Name = createVlanDto.Name,
            Number = createVlanDto.Number,
            Description = createVlanDto.Description
        };

        _context.Vlans.Add(vlan);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetVlan), new { id = vlan.Id }, vlan);
    }
}

// DTO to separate API model from Core entity
public record CreateVlanDto(int Number, string? Name, string? Description);
