using IPAM.Infrastructure.Data;
using MassTransit;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Add services to the container.

// Add support for API controllers
builder.Services.AddControllers();

// Configure OpenAPI/Swagger for API documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure the database context
var connectionString = builder.Configuration.GetConnectionString("IpamDatabase");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString, npgsqlOptions =>
    {
        npgsqlOptions.MigrationsAssembly("IPAM.Infrastructure"); // Ensure migrations are found in the Infrastructure project
    })
    .UseSnakeCaseNamingConvention());

// Configure MassTransit for RabbitMQ
builder.Services.AddMassTransit(busConfigurator =>
{
    busConfigurator.SetKebabCaseEndpointNameFormatter();
    
    busConfigurator.UsingRabbitMq((context, rabbitMqConfigurator) =>
    {
        var messageBrokerConfig = builder.Configuration.GetSection("MessageBroker");
        rabbitMqConfigurator.Host(messageBrokerConfig["Host"], "/", h =>
        {
            h.Username(messageBrokerConfig["Username"]);
            h.Password(messageBrokerConfig["Password"]);
        });
    });
});


var app = builder.Build();

// 2. Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Enable authorization (if needed in the future)
// app.UseAuthorization();

// Map controller routes
app.MapControllers();

app.Run();
