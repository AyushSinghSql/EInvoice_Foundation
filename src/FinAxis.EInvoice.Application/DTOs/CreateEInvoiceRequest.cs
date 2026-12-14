namespace FinAxis.EInvoice.Application.DTOs;

public sealed class CreateEInvoiceRequest
{
    public Guid EntityId { get; set; }
    public string DocumentType { get; set; } = "INVOICE";
    public string Direction { get; set; } = "OUTGOING";
    public DateOnly IssueDate { get; set; }
    public DateOnly? DueDate { get; set; }
    public string CurrencyCode { get; set; } = "AED";
    public string? BuyerName { get; set; }
    public string? BuyerTin { get; set; }
    public string? BuyerTrn { get; set; }
    public string? BuyerEndpointId { get; set; }
    public string? BuyerEndpointScheme { get; set; }
    public Guid? OriginalDocumentId { get; set; }
    public List<CreateEInvoiceLineRequest> Lines { get; set; } = [];
}

public sealed class CreateEInvoiceLineRequest
{
    public string? ItemCode { get; set; }
    public string Description { get; set; } = null!;
    public decimal Quantity { get; set; }
    public string? UnitCode { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public string TaxCategory { get; set; } = null!;
    public decimal TaxRate { get; set; }
}
