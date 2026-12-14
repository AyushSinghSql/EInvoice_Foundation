namespace FinAxis.EInvoice.Infrastructure.AspProviders;

// Development-only placeholder. Replace with a real accredited ASP adapter.
public sealed class PlaceholderAspProvider : IEInvoiceAspProvider
{
    public string ProviderCode => "ASP_A";

    public Task<AspSubmissionResult> SubmitAsync(AspSubmissionRequest request, CancellationToken ct)
        => throw new NotImplementedException(
            "Configure this adapter against the selected ASP sandbox contract.");

    public Task<AspStatusResult> GetStatusAsync(string referenceId, CancellationToken ct)
        => throw new NotImplementedException(
            "Configure status retrieval against the selected ASP sandbox contract.");
}
