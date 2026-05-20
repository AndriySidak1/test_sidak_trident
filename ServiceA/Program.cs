using Contracts;
using MassTransit;
using ServiceA.Consumers;
using ServiceC.Protos;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ServiceAConsumer>();

    // ServiceA sends to itself on "service-a", and to ServiceB on "service-b"
    x.AddRequestClient<ServiceARequest>(new Uri("queue:service-a"));
    x.AddRequestClient<ServiceBRequest>(new Uri("queue:service-b"));

    x.UsingRabbitMq((ctx, cfg) =>
    {
        var rabbit = builder.Configuration.GetSection("RabbitMQ");
        cfg.Host(rabbit["Host"] ?? "localhost", rabbit["VHost"] ?? "/", h =>
        {
            h.Username(rabbit["Username"] ?? "guest");
            h.Password(rabbit["Password"] ?? "guest");
        });

        cfg.ReceiveEndpoint("service-a", e =>
        {
            e.ConfigureConsumer<ServiceAConsumer>(ctx);
        });
    });
});

builder.Services.AddGrpcClient<ServiceCGrpc.ServiceCGrpcClient>(o =>
{
    o.Address = new Uri(builder.Configuration["ServiceC:GrpcUrl"] ?? "http://localhost:5003");
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
