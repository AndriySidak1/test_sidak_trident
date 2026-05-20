using Contracts;
using MassTransit;

namespace ServiceB.Consumers;

public class ServiceBConsumer : IConsumer<ServiceBRequest>
{
    private readonly ILogger<ServiceBConsumer> _logger;

    public ServiceBConsumer(ILogger<ServiceBConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<ServiceBRequest> context)
    {
        _logger.LogInformation("ServiceB processing request {CorrelationId}", context.Message.CorrelationId);

        await Task.Delay(100); 

        await context.RespondAsync(new ServiceBResponse(context.Message.CorrelationId, Success: true));
    }
}
