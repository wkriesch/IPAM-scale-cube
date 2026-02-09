using IPAM.Core.Entities;
using Microsoft.EntityFrameworkCore;
using EFCore.NamingConventions;

namespace IPAM.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Section> Sections => Set<Section>();
    public DbSet<Vlan> Vlans => Set<Vlan>();
    public DbSet<Subnet> Subnets => Set<Subnet>();
    public DbSet<IpAddress> IpAddresses => Set<IpAddress>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Converte todos os nomes de tabelas e colunas para o padrão snake_case
        modelBuilder.UseSnakeCaseNamingConvention();

        // Subnet Configuration
        modelBuilder.Entity<Subnet>(entity =>
        {
            entity.Property(e => e.Network).HasColumnType("cidr");
            
            entity.HasOne(d => d.Section)
                .WithMany(p => p.Subnets)
                .HasForeignKey(d => d.SectionId);

            entity.HasOne(d => d.Vlan)
                .WithMany(p => p.Subnets)
                .HasForeignKey(d => d.VlanId);
                
            entity.HasOne(d => d.MasterSubnet)
                .WithMany()
                .HasForeignKey(d => d.MasterSubnetId);
        });

        // IpAddress Configuration
        modelBuilder.Entity<IpAddress>(entity =>
        {
            entity.Property(e => e.Address).HasColumnType("inet");
            // A conversão de `MacAddress` para `macaddr` é feita por padrão pelo provider Npgsql se a propriedade for do tipo PhysicalAddress,
            // mas como é string, podemos manter a anotação para garantir.
            // entity.Property(e => e.MacAddress).HasColumnType("macaddr");

            entity.HasIndex(e => new { e.SubnetId, e.Address }).IsUnique();

            entity.HasOne(d => d.Subnet)
                .WithMany(p => p.IpAddresses)
                .HasForeignKey(d => d.SubnetId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
