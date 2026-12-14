using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinAxis.EInvoice.Domain.Entities;

[Table("document_line", Schema = "einvoice")]
public sealed class EInvoiceDocumentLine
{
    [Key, Column("line_id")] public long LineId { get; set; }
    [Column("tenant_id")] public Guid TenantId { get; set; }
    [Column("entity_id")] public Guid EntityId { get; set; }
    [Column("document_id")] public Guid DocumentId { get; set; }
    [Column("line_number")] public int LineNumber { get; set; }
    [Column("item_code")] public string? ItemCode { get; set; }
    [Column("description")] public string Description { get; set; } = null!;
    [Column("quantity")] public decimal Quantity { get; set; }
    [Column("unit_code")] public string? UnitCode { get; set; }
    [Column("unit_price")] public decimal UnitPrice { get; set; }
    [Column("discount_amount")] public decimal DiscountAmount { get; set; }
    [Column("line_extension_amount")] public decimal LineExtensionAmount { get; set; }
    [Column("tax_category")] public string? TaxCategory { get; set; }
    [Column("tax_rate")] public decimal TaxRate { get; set; }
    [Column("tax_amount")] public decimal TaxAmount { get; set; }
}
