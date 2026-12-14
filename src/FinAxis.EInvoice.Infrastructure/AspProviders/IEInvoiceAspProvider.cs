namespace FinAxis.EInvoice.Infrastructure.AspProviders;

public interface IEInvoiceAspProvider
{
    string ProviderCode { get; }
    Task<AspSubmissionResult> SubmitAsync(AspSubmissionRequest request, CancellationToken ct);
    Task<AspStatusResult> GetStatusAsync(string referenceId, CancellationToken ct);
}

public sealed record AspSubmissionRequest(
    Guid TenantId, Guid EntityId, Guid DocumentId,
    string InvoiceNumber, string XmlContent, string IdempotencyKey);

public sealed record AspSubmissionResult(
    bool Success, string? AspReference, string Status,
    string? ErrorCode = null, string? ErrorMessage = null);

public sealed record AspStatusResult(
    string? ExchangeStatus, string? ReportingStatus,
    string? ErrorCode = null, string? ErrorMessage = null);
