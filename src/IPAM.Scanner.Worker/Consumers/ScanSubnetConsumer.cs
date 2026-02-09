using IPAM.Application.Messages;
using IPAM.Infrastructure.Data;
using IPAM.Core.Entities;
using MassTransit;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace IPAM.Scanner.Worker.Consumers;

public class ScanSubnetConsumer : IConsumer<ScanSubnetRequest>
{
    private readonly ILogger<ScanSubnetConsumer> _logger;
    private readonly AppDbContext _context;

    public ScanSubnetConsumer(ILogger<ScanSubnetConsumer> logger, AppDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task Consume(ConsumeContext<ScanSubnetRequest> context)
    {
        var request = context.Message;
        _logger.LogInformation("Iniciando Scan da Subnet: {Network} (ID: {Id})", request.Network, request.SubnetId);

        var subnet = await _context.Subnets.FindAsync(request.SubnetId);
        if (subnet is null)
        {
            _logger.LogWarning("Subnet com ID {Id} não encontrada.", request.SubnetId);
            return;
        }

        // 1. Simulação de Scan ICMP/SNMP
        await Task.Delay(1000); // Simula o trabalho
        var discoveredIpString = "192.168.1.10"; // IP Fixo para o exemplo
        var discoveredIp = IPAddress.Parse(discoveredIpString);

        // 2. Tenta encontrar o IP existente
        var existingIp = await _context.IpAddresses
            .FirstOrDefaultAsync(ip => ip.SubnetId == request.SubnetId && ip.Address.Equals(discoveredIp));

        if (existingIp != null)
        {
            _logger.LogInformation("IP {Ip} já existe. Atualizando LastSeen.", discoveredIpString);
            existingIp.LastSeen = DateTime.UtcNow;
            existingIp.State = "Active";
        }
        else
        {
            _logger.LogInformation("IP {Ip} é novo. Criando registro.", discoveredIpString);
            var newIp = new IpAddress
            {
                SubnetId = request.SubnetId,
                Address = discoveredIp,
                State = "Active",
                LastSeen = DateTime.UtcNow,
                Hostname = "mock-device-01.local",
                MacAddress = "00:1A:2B:3C:4D:5E"
            };
            _context.IpAddresses.Add(newIp);
        }

        // 3. Atualiza a Subnet e salva tudo
        subnet.LastScan = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        
        _logger.LogInformation("Scan finalizado e dados salvos para {Network}", request.Network);
    }
}
