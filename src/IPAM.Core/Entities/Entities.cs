using System.Net;

namespace IPAM.Core.Entities;

public class Section
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Subnet> Subnets { get; set; } = new List<Subnet>();
}

public class Vlan
{
    public Guid Id { get; set; }
    public int Number { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Subnet> Subnets { get; set; } = new List<Subnet>();
}

public class Subnet
{
    public Guid Id { get; set; }
    public Guid SectionId { get; set; }
    public Section Section { get; set; } = null!;
    public Guid? VlanId { get; set; }
    public Vlan? Vlan { get; set; }
    public string Network { get; set; } = string.Empty; // Usaremos string para mapear CIDR no Postgres via Npgsql
    public bool IsPool { get; set; }
    public Guid? MasterSubnetId { get; set; }
    public Subnet? MasterSubnet { get; set; }
    public string? Description { get; set; }
    public DateTime? LastScan { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<IpAddress> IpAddresses { get; set; } = new List<IpAddress>();
}

public class IpAddress
{
    public Guid Id { get; set; }
    public Guid SubnetId { get; set; }
    public Subnet Subnet { get; set; } = null!;
    public IPAddress Address { get; set; } = null!;
    public string? MacAddress { get; set; }
    public string? Hostname { get; set; }
    public string State { get; set; } = "Active";
    public string? Description { get; set; }
    public DateTime? LastSeen { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
