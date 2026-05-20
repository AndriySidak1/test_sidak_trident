namespace Contracts;

public record ServiceARequest(Guid CorrelationId);
public record ServiceAResponse(Guid CorrelationId, bool Success);

public record ServiceBRequest(Guid CorrelationId);
public record ServiceBResponse(Guid CorrelationId, bool Success);
