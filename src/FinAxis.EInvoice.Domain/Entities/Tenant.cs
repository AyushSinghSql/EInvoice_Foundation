using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinAxis.EInvoice.Domain.Entities;

[Table("tenant", Schema = "einvoice")]
public sealed class Tenant
{
    [Key, Column("tenant_id")] public Guid TenantId { get; set; }
    [Column("tenant_code")] public string TenantCode { get; set; } = null!;
    [Column("tenant_name")] public string TenantName { get; set; } = null!;
    [Column("email")] public string? Email { get; set; }
    [Column("country_code")] public string CountryCode { get; set; } = "AE";
    [Column("subscription_status")] public string SubscriptionStatus { get; set; } = "TRIAL";
    [Column("is_active")] public bool IsActive { get; set; } = true;
    [Column("created_at")] public DateTime CreatedAt { get; set; }
    [Column("modified_at")] public DateTime? ModifiedAt { get; set; }
}
