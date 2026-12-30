using Kovan.Infrastructure;
using Kovan.Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
builder.Services.AddMessaging(builder.Configuration);
host.Run();
