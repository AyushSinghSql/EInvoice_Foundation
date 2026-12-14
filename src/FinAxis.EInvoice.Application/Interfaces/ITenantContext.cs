namespace FinAxis.EInvoice.Application.Interfaces;

public interface ITenantContext
{
    Guid TenantId { get; }
    string UserId { get; }
}
