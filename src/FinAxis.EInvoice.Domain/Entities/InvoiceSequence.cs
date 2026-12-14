using System.ComponentModel.DataAnnotations; using System.ComponentModel.DataAnnotations.Schema;
namespace FinAxis.EInvoice.Domain.Entities;
[Table("invoice_sequence",Schema="einvoice")]
public sealed class InvoiceSequence { [Key,Column("sequence_id")] public long SequenceId {get;set;} [Column("tenant_id")] public Guid TenantId {get;set;} [Column("entity_id")] public Guid EntityId {get;set;} [Column("document_type")] public string DocumentType {get;set;}=null!; [Column("financial_year")] public string FinancialYear {get;set;}=null!; [Column("prefix")] public string? Prefix {get;set;} [Column("next_number")] public long NextNumber {get;set;}=1; [Column("created_at")] public DateTime CreatedAt {get;set;} }
