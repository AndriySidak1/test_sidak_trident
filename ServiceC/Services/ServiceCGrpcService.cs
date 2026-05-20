using Grpc.Core;
using ServiceC.Protos;

namespace ServiceC.Services;

public class ServiceCGrpcService : ServiceCGrpc.ServiceCGrpcBase
{
    private readonly ILogger<ServiceCGrpcService> _logger;

    public ServiceCGrpcService(ILogger<ServiceCGrpcService> logger)
    {
        _logger = logger;
    }

    public override Task<ProcessReply> Process(ProcessRequest request, ServerCallContext context)
    {
        if (string.IsNullOrEmpty(request.CorrelationId))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "CorrelationId is required"));

        _logger.LogInformation(
            "ServiceC processing gRPC request {CorrelationId} — A={A}, B={B}",
            request.CorrelationId, request.ServiceAResult, request.ServiceBResult);

        var success = request.ServiceAResult && request.ServiceBResult;

        return Task.FromResult(new ProcessReply { Success = success });
    }
}
