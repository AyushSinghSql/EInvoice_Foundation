namespace FinAxis.EInvoice.Infrastructure.AspProviders;

public interface IAspProviderFactory
{
    IEInvoiceAspProvider GetProvider(string providerCode);
}

public sealed class AspProviderFactory(IEnumerable<IEInvoiceAspProvider> providers)
    : IAspProviderFactory
{
    public IEInvoiceAspProvider GetProvider(string providerCode) =>
        providers.FirstOrDefault(p => string.Equals(
            p.ProviderCode, providerCode, StringComparison.OrdinalIgnoreCase))
        ?? throw new InvalidOperationException($"ASP provider '{providerCode}' is not registered.");
}
