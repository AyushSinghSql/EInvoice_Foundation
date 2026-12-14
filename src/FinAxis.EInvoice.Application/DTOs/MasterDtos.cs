namespace FinAxis.EInvoice.Application.DTOs;
public sealed record AspProviderRequest(string AspCode,string AspName,string? ApiBaseUrl,string? DocumentationUrl,bool SupportsOutgoing,bool SupportsIncoming,bool SupportsCreditNotes,bool SupportsWebhooks,bool IsAccredited,string AccreditationStatus,bool IsActive);
public sealed record AspEntityConfigRequest(Guid EntityId,long AspId,string Environment,string? CredentialSecretRef,string? ApiKeySecretRef,string? ParticipantId,string? ParticipantScheme,string OnboardingStatus,bool IsActive);
public sealed record EntityEndpointRequest(Guid EntityId,string ParticipantScheme,string ParticipantIdentifier,string RegistrationStatus,DateTime? ValidFrom,DateTime? ValidTo);
public sealed record InvoiceSequenceRequest(Guid EntityId,string DocumentType,string FinancialYear,string? Prefix,long NextNumber);
public sealed record LegalEntityRequest(string EntityCode,string LegalName,string? TradeName,string? Tin,string? Trn,string CountryCode,string CurrencyCode,string? AddressLine1,string? AddressLine2,string? City,string? Emirate,string? PostalCode,string? Email,string? Phone,bool IsVatRegistered,bool IsActive);
