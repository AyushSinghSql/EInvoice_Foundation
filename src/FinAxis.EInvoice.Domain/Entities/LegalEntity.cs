using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinAxis.EInvoice.Domain.Entities;

[Table("legal_entity", Schema = "einvoice")]
public sealed class LegalEntity
{
    [Key, Column("entity_id")] public Guid EntityId { get; set; }
    [Column("tenant_id")] public Guid TenantId { get; set; }
    [Column("entity_code")] public string EntityCode { get; set; } = null!;
    [Column("legal_name")] public string LegalName { get; set; } = null!;
    [Column("trade_name")] public string? TradeName { get; set; }
    [Column("tin")] public string? Tin { get; set; }
    [Column("trn")] public string? Trn { get; set; }
    [Column("country_code")] public string CountryCode { get; set; } = "AE";
    [Column("currency_code")] public string CurrencyCode { get; set; } = "AED";
    [Column("address_line1")] public string? AddressLine1 { get; set; }
    [Column("address_line2")] public string? AddressLine2 { get; set; }
    [Column("city")] public string? City { get; set; }
    [Column("emirate")] public string? Emirate { get; set; }
    [Column("postal_code")] public string? PostalCode { get; set; }
    [Column("email")] public string? Email { get; set; }
    [Column("phone")] public string? Phone { get; set; }
    [Column("is_vat_registered")] public bool IsVatRegistered { get; set; }
    [Column("is_active")] public bool IsActive { get; set; } = true;
    [Column("created_at")] public DateTime CreatedAt { get; set; }
    [Column("modified_at")] public DateTime? ModifiedAt { get; set; }
}
