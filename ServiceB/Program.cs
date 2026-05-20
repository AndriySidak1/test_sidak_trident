using MassTransit;
using Microsoft.Extensions.Hosting;
using ServiceB.Consumers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ServiceBConsumer>();

    x.UsingRabbitMq((ctx, cfg) =>
    {
        var rabbit = builder.Configuration.GetSection("RabbitMQ");
        cfg.Host(rabbit["Host"] ?? "localhost", rabbit["VHost"] ?? "/", h =>
        {
            h.Username(rabbit["Username"] ?? "guest");
            h.Password(rabbit["Password"] ?? "guest");
        });

        cfg.ReceiveEndpoint("service-b", e =>
        {
            e.ConfigureConsumer<ServiceBConsumer>(ctx);
        });
    });
});

var host = builder.Build();
host.Run();
