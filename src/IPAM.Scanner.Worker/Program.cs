using IPAM.Infrastructure.Data;
using IPAM.Scanner.Worker.Consumers;
using MassTransit;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

// 1. Dependency Injection Configuration

// Add DbContext
var connectionString = builder.Configuration.GetConnectionString("IpamDatabase");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString, npgsqlOptions =>
    {
        npgsqlOptions.MigrationsAssembly("IPAM.Infrastructure");
    })
    .UseSnakeCaseNamingConvention());

// Add MassTransit for RabbitMQ
builder.Services.AddMassTransit(busConfigurator =>
{
    busConfigurator.SetKebabCaseEndpointNameFormatter();
    
    // Automatically discover and register all consumers in this assembly
    busConfigurator.AddConsumersFromNamespaceContaining<ScanSubnetConsumer>();
    
    busConfigurator.UsingRabbitMq((context, rabbitMqConfigurator) =>
    {
        var messageBrokerConfig = builder.Configuration.GetSection("MessageBroker");
        rabbitMqConfigurator.Host(messageBrokerConfig["Host"], "/", h =>
        {
            h.Username(messageBrokerConfig["Username"]);
            h.Password(messageBrokerConfig["Password"]);
        });

        // Configure endpoints for all registered consumers
        rabbitMqConfigurator.ConfigureEndpoints(context);
    });
});


var host = builder.Build();
host.Run();
