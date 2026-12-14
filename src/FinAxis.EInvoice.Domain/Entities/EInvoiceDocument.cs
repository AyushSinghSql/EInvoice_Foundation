using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinAxis.EInvoice.Domain.Entities;

[Table("document", Schema = "einvoice")]
public sealed class EInvoiceDocument
{
    [Key, Column("document_id")] public Guid DocumentId { get; set; }
    [Column("tenant_id")] public Guid TenantId { get; set; }
    [Column("entity_id")] public Guid EntityId { get; set; }
    [Column("document_number")] public string DocumentNumber { get; set; } = null!;
    [Column("document_type")] public string DocumentType { get; set; } = "INVOICE";
    [Column("direction")] public string Direction { get; set; } = "OUTGOING";
    [Column("issue_date")] public DateOnly IssueDate { get; set; }
    [Column("due_date")] public DateOnly? DueDate { get; set; }
    [Column("currency_code")] public string CurrencyCode { get; set; } = "AED";
    [Column("supplier_name")] public string? SupplierName { get; set; }
    [Column("supplier_tin")] public string? SupplierTin { get; set; }
    [Column("supplier_trn")] public string? SupplierTrn { get; set; }
    [Column("buyer_name")] public string? BuyerName { get; set; }
    [Column("buyer_tin")] public string? BuyerTin { get; set; }
    [Column("buyer_trn")] public string? BuyerTrn { get; set; }
    [Column("buyer_endpoint_id")] public string? BuyerEndpointId { get; set; }
    [Column("buyer_endpoint_scheme")] public string? BuyerEndpointScheme { get; set; }
    [Column("subtotal")] public decimal Subtotal { get; set; }
    [Column("discount_amount")] public decimal DiscountAmount { get; set; }
    [Column("taxable_amount")] public decimal TaxableAmount { get; set; }
    [Column("tax_amount")] public decimal TaxAmount { get; set; }
    [Column("total_amount")] public decimal TotalAmount { get; set; }
    [Column("amount_paid")] public decimal AmountPaid { get; set; }
    [Column("amount_due")] public decimal AmountDue { get; set; }
    [Column("document_status")] public string DocumentStatus { get; set; } = "DRAFT";
    [Column("original_document_id")] public Guid? OriginalDocumentId { get; set; }
    [Column("external_reference")] public string? ExternalReference { get; set; }
    [Column("xml_storage_key")] public string? XmlStorageKey { get; set; }
    [Column("pdf_storage_key")] public string? PdfStorageKey { get; set; }
    [Column("created_by")] public string? CreatedBy { get; set; }
    [Column("created_at")] public DateTime CreatedAt { get; set; }
    [Column("modified_at")] public DateTime? ModifiedAt { get; set; }
    public ICollection<EInvoiceDocumentLine> Lines { get; set; } = new List<EInvoiceDocumentLine>();
}
