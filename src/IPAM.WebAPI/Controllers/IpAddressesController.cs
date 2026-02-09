using IPAM.Infrastructure.Data;
using IPAM.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.NetworkInformation;

namespace IPAM.WebAPI.Controllers;

[ApiController]
[Route("api/subnets/{subnetId}/ipaddresses")]
public class IpAddressesController : ControllerBase
{
    private readonly AppDbContext _context;

    public IpAddressesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/subnets/{subnetId}/ipaddresses
    [HttpGet]
    public async Task<ActionResult<IEnumerable<IpAddress>>> GetIpAddresses(Guid subnetId)
    {
        var ipAddresses = await _context.IpAddresses
            .Where(ip => ip.SubnetId == subnetId)
            .AsNoTracking()
            .ToListAsync();

        return Ok(ipAddresses);
    }
    
    // POST: api/subnets/{subnetId}/ipaddresses
    [HttpPost]
    public async Task<ActionResult<IpAddress>> ReserveIpAddress(Guid subnetId, ReserveIpAddressDto reserveDto)
    {
        var subnet = await _context.Subnets.FindAsync(subnetId);
        if (subnet == null)
        {
            return NotFound("Subnet not found.");
        }
        
        var ipAddress = new IpAddress
        {
            SubnetId = subnetId,
            Address = IPAddress.Parse(reserveDto.IpAddress),
            MacAddress = reserveDto.MacAddress,
            Hostname = reserveDto.Hostname,
            Description = reserveDto.Description,
            State = "Reserved"
        };
        
        _context.IpAddresses.Add(ipAddress);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetIpAddress), new { subnetId = subnetId, id = ipAddress.Id }, ipAddress);
    }

    // This would need a separate route as it's not nested under a subnet anymore
    // GET: api/ipaddresses/{id} 
    [HttpGet("/api/ipaddresses/{id}")]
    public async Task<ActionResult<IpAddress>> GetIpAddress(Guid id)
    {
        var ipAddress = await _context.IpAddresses.FindAsync(id);

        if (ipAddress == null)
        {
            return NotFound();
        }

        return Ok(ipAddress);
    }
}

public record ReserveIpAddressDto(string IpAddress, string? Hostname, string? MacAddress, string? Description);
