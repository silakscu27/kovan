using Kovan.Infrastructure;
using Kovan.Background;
using Kovan.Infrastructure.Messaging;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHostedService<Worker>();
builder.Services.AddMessaging(builder.Configuration);

using var host = builder.Build();

if (builder.Configuration.GetValue<bool>("InitializeRabbitMq"))
{
    var topology = host.Services
        .GetRequiredService<RabbitMqTopology>();

    await topology.InitializeAsync();

    Console.WriteLine("RabbitMQ topology initialized.");

    return;
}

host.Run();