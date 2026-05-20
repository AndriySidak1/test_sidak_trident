using Contracts;
using MassTransit;

namespace ServiceA.Consumers;

public class ServiceAConsumer : IConsumer<ServiceARequest>
{
    private readonly ILogger<ServiceAConsumer> _logger;

    public ServiceAConsumer(ILogger<ServiceAConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<ServiceARequest> context)
    {
        _logger.LogInformation("ServiceA processing request {CorrelationId}", context.Message.CorrelationId);

        try
        {
            await Task.Delay(100); // simulate work

            await context.RespondAsync(new ServiceAResponse(context.Message.CorrelationId, Success: true));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ServiceA failed to process {CorrelationId}", context.Message.CorrelationId);
            throw;
        }
    }
}
