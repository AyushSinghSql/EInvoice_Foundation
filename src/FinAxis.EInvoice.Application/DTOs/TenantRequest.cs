namespace FinAxis.EInvoice.Application.DTOs;
public sealed record TenantRequest(string TenantCode,string TenantName,string? Email,string CountryCode,string SubscriptionStatus,bool IsActive);
