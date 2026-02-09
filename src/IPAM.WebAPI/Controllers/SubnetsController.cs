using IPAM.Infrastructure.Data;
using IPAM.Core.Entities;
using IPAM.Application.Messages;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace IPAM.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubnetsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IPublishEndpoint _publishEndpoint;

    public SubnetsController(AppDbContext context, IPublishEndpoint publishEndpoint)
    {
        _context = context;
        _publishEndpoint = publishEndpoint;
    }

    // GET: api/subnets
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Subnet>>> GetSubnets([FromQuery] Guid? sectionId)
    {
        var query = _context.Subnets.AsNoTracking();

        if (sectionId.HasValue)
        {
            query = query.Where(s => s.SectionId == sectionId.Value);
        }

        var subnets = await query.Include(s => s.Vlan).OrderBy(s => s.Network).ToListAsync();
        return Ok(subnets);
    }

    // GET: api/subnets/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Subnet>> GetSubnet(Guid id)
    {
        // Include related entities for a detailed view
        var subnet = await _context.Subnets
            .Include(s => s.Section)
            .Include(s => s.Vlan)
            .Include(s => s.IpAddresses)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (subnet == null)
        {
            return NotFound();
        }

        return Ok(subnet);
    }

    // POST: api/subnets
    [HttpPost]
    public async Task<ActionResult<Subnet>> CreateSubnet(CreateSubnetDto createSubnetDto)
    {
        // Basic validation for CIDR notation
        if (!IPNetwork.TryParse(createSubnetDto.Network, out _))
        {
            return BadRequest("Invalid CIDR notation for Network.");
        }

        var subnet = new Subnet
        {
            SectionId = createSubnetDto.SectionId,
            VlanId = createSubnetDto.VlanId,
            Network = createSubnetDto.Network,
            Description = createSubnetDto.Description,
            MasterSubnetId = createSubnetDto.MasterSubnetId,
            IsPool = createSubnetDto.IsPool
        };

        _context.Subnets.Add(subnet);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetSubnet), new { id = subnet.Id }, subnet);
    }
    
    // POST: api/subnets/{id}/scan
    [HttpPost("{id}/scan")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RequestScan(Guid id)
    {
        var subnet = await _context.Subnets.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);

        if (subnet == null)
        {
            return NotFound();
        }

        await _publishEndpoint.Publish(new ScanSubnetRequest
        {
            SubnetId = subnet.Id,
            Network = subnet.Network
        });

        return Accepted();
    }
}

public record CreateSubnetDto(
    Guid SectionId,
    string Network,
    string? Description,
    Guid? VlanId,
    Guid? MasterSubnetId,
    bool IsPool = false
);
