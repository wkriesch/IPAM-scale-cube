namespace IPAM.Application.Messages;

public record ScanSubnetRequest
{
    public Guid SubnetId { get; init; }
    public string Network { get; init; } = string.Empty;
}

public record IpDiscovered
{
    public Guid SubnetId { get; init; }
    public string IpAddress { get; init; } = string.Empty;
    public string? MacAddress { get; init; }
    public string? Hostname { get; init; }
}
