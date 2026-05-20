using ServiceC.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();

var app = builder.Build();

app.MapGrpcService<ServiceCGrpcService>();
app.MapGet("/", () => "ServiceC gRPC is running. Use a gRPC client to call it.");

app.Run();
