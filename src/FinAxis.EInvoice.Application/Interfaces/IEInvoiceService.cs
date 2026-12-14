using FinAxis.EInvoice.Application.DTOs;

namespace FinAxis.EInvoice.Application.Interfaces;

public interface IEInvoiceService
{
    Task<Guid> CreateAsync(CreateEInvoiceRequest request, CancellationToken cancellationToken);
    Task<EInvoiceDocumentResponse?> GetByIdAsync(Guid documentId, CancellationToken cancellationToken);
    Task<Guid> QueueSubmissionAsync(Guid documentId, CancellationToken cancellationToken);
}

public sealed class EInvoiceDocumentResponse
{
    public Guid DocumentId { get; set; }
    public string DocumentNumber { get; set; } = "";
    public string DocumentStatus { get; set; } = "";
    public decimal TotalAmount { get; set; }
}
