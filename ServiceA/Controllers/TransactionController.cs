using Contracts;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using ServiceC.Protos;

namespace ServiceA.Controllers;

[ApiController]
[Route("[controller]")]
public class TransactionController : ControllerBase
{
    private readonly IRequestClient<ServiceARequest> _serviceAClient;
    private readonly IRequestClient<ServiceBRequest> _serviceBClient;
    private readonly ServiceCGrpc.ServiceCGrpcClient _serviceCClient;
    private readonly ILogger<TransactionController> _logger;

    public TransactionController(
        IRequestClient<ServiceARequest> serviceAClient,
        IRequestClient<ServiceBRequest> serviceBClient,
        ServiceCGrpc.ServiceCGrpcClient serviceCClient,
        ILogger<TransactionController> logger)
    {
        _serviceAClient = serviceAClient;
        _serviceBClient = serviceBClient;
        _serviceCClient = serviceCClient;
        _logger = logger;
    }

    [HttpPost("start")]
    public async Task<IActionResult> StartTransaction(CancellationToken cancellationToken)
    {
        var correlationId = NewId.NextGuid();
        _logger.LogInformation("Transaction started: {CorrelationId}", correlationId);

        try
        {
            // Step 1 — publish to A and B via RabbitMQ simultaneously, await both
            var taskA = _serviceAClient.GetResponse<ServiceAResponse>(
                new ServiceARequest(correlationId), cancellationToken);

            var taskB = _serviceBClient.GetResponse<ServiceBResponse>(
                new ServiceBRequest(correlationId), cancellationToken);

            await Task.WhenAll(taskA, taskB);

            var resultA = (await taskA).Message;
            var resultB = (await taskB).Message;

            _logger.LogInformation("RabbitMQ phase done — A={A}, B={B}", resultA.Success, resultB.Success);

            // Step 2 — call Service C synchronously via gRPC
            var grpcReply = await _serviceCClient.ProcessAsync(
                new ProcessRequest
                {
                    CorrelationId = correlationId.ToString(),
                    ServiceAResult = resultA.Success,
                    ServiceBResult = resultB.Success
                },
                cancellationToken: cancellationToken);

            _logger.LogInformation("gRPC phase done — C={C}", grpcReply.Success);

            return Ok(new
            {
                CorrelationId = correlationId,
                ServiceA    = resultA.Success,
                ServiceB    = resultB.Success,
                ServiceC    = grpcReply.Success,
                Success     = resultA.Success && resultB.Success && grpcReply.Success
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Transaction {CorrelationId} failed", correlationId);
            return StatusCode(500, new { CorrelationId = correlationId, Error = ex.Message });
        }
    }
}
