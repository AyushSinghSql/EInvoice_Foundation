# Fin-Axis UAE E-Invoicing Foundation

Starter foundation for a multi-tenant UAE e-invoicing SaaS platform.

## Architecture
- Separate PostgreSQL database: `finaxis_einvoice`
- Shared database across tenants, isolated by `tenant_id` and `entity_id`
- One active ASP assignment per legal entity (same provider for AR and AP)
- ASP adapter abstraction, invoice APIs, and background worker skeleton
- ASP.NET Core 9 / EF Core 9

## Projects
- `src/FinAxis.EInvoice.Domain`
- `src/FinAxis.EInvoice.Application`
- `src/FinAxis.EInvoice.Infrastructure`
- `src/FinAxis.EInvoice.API`
- `src/FinAxis.EInvoice.Worker`

## Build
Requires .NET 9 SDK and PostgreSQL.

```bash
dotnet restore FinAxis.EInvoice.sln
dotnet build FinAxis.EInvoice.sln
```

Configure `ConnectionStrings__EInvoiceDb` using an environment variable. Do not commit production credentials.

## Database
Run `database/001_initial_schema.sql` against the new database. The script creates the `einvoice` schema and foundation tables.

## Important production work still required
This is a foundation/starter solution, not a certified or production-ready UAE compliance implementation. Before live use:
1. Implement and test the complete current PINT AE UBL mapping, XSD and Schematron/business-rule validation.
2. Implement each ASP adapter against that provider's current sandbox/API contract.
3. Implement authenticated tenant membership, legal-entity permissions, webhook signature verification, and RLS policies for every tenant-owned table.
4. Add durable queue claiming with `FOR UPDATE SKIP LOCKED`, leases, idempotency, retry/dead-letter handling, and transaction-safe submission.
5. Add full VAT scenarios, official code lists, credit/debit note eligibility rules, incoming invoice parsing, and accounting approvals.
6. Verify current UAE legislation, deadlines, ASP accreditation and data residency requirements with official sources and qualified advisers.

The sample ASP providers are placeholders and are not real accredited providers.

## CRUD API starter endpoints (ASP.NET Core 9)

The API project now includes tenant-scoped CRUD endpoints for the main editable resources. All list endpoints support paging (default 50, maximum 200); selected lists also support search/status/date filters.

| Resource | Route | Operations |
|---|---|---|
| Tenants (platform administration) | `/api/tenants` | GET list/detail, POST, PUT, DELETE (delete blocked when legal entities exist) |
| Legal entities | `/api/legal-entities` | GET list/detail, POST, PUT, DELETE (delete blocked when documents exist) |
| ASP providers (platform administration) | `/api/asp-providers` | GET list/detail, POST, PUT, DELETE (delete blocked when assigned) |
| ASP assignment/configuration | `/api/asp-entity-configs` | GET list/detail, POST, PUT, DELETE |
| Entity Peppol endpoints | `/api/entity-endpoints` | GET list/detail, POST, PUT, DELETE |
| Invoice sequences | `/api/invoice-sequences` | GET list/detail, POST, PUT, DELETE |
| E-invoice documents | `/api/einvoice/documents` | GET filtered/paged list, GET detail with lines, POST, PUT draft, DELETE draft |

Invoice lines are created/replaced as part of the invoice POST/PUT request. The invoice API currently calculates basic line net and tax totals from the supplied tax rate; this is a development convenience, not a replacement for the UAE PINT AE calculation and validation engine.

### Authentication and tenant isolation

The API now expects JWT bearer authentication. Configure `Authentication:Authority` and `Authentication:Audience` for your existing Fin-Axis identity provider. The access token must contain a trusted `tenant_id` UUID claim. Tenant-scoped controllers derive tenant scope from that claim; they do not accept tenant IDs from the request body or query string. Platform-wide tenant and ASP-provider administration requires the `PlatformAdmin` role. Integrate and test these claim/role mappings with the production Fin-Axis issuer before deployment. Do not use a caller-controlled tenant header as a substitute.

### Important API limitations

This is still a foundation project, not a production-ready UAE e-invoicing product. Submission attempts, status history, queue rows, webhook events and audit logs are operational/audit records and should not receive unrestricted generic PUT/DELETE endpoints. They need controlled worker/webhook commands and read-only query endpoints with strict authorization. ASP configuration stores secret-manager references only; never submit raw credentials in these APIs. The placeholder ASP adapter does not submit invoices. PINT AE XML generation, XSD/Schematron validation, accreditation verification, incoming invoice processing, credit/debit-note rules, idempotent queue processing, webhook signature verification, and full audit coverage remain to be implemented.

### Example invoice create request

```json
{
  "entityId": "00000000-0000-0000-0000-000000000001",
  "documentType": "INVOICE",
  "direction": "OUTGOING",
  "issueDate": "2026-12-12",
  "dueDate": "2027-01-11",
  "currencyCode": "AED",
  "buyerName": "Example Buyer LLC",
  "buyerTrn": "100000000000003",
  "lines": [
    {
      "itemCode": "CONSULTING",
      "description": "Consulting services",
      "quantity": 10,
      "unitCode": "HUR",
      "unitPrice": 100,
      "discountAmount": 0,
      "taxCategory": "STANDARD",
      "taxRate": 5
    }
  ]
}
```

### Run locally

1. Run `database/001_initial_schema.sql` against the dedicated PostgreSQL database.
2. Set the connection string and JWT authority/audience in user secrets or environment variables (do not commit production secrets).
3. Ensure the identity provider issues `tenant_id` and, for platform administrators, the `PlatformAdmin` role.
4. Run `dotnet restore` and `dotnet run --project src/FinAxis.EInvoice.API`.
5. Use Swagger in Development to exercise the routes with a valid bearer token.

The source package has not been compiled or integration-tested in this environment because the .NET SDK is unavailable here. Run `dotnet build FinAxis.EInvoice.sln` and test against a disposable PostgreSQL database before merging.
