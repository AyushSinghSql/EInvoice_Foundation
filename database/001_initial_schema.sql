-- Fin-Axis UAE E-Invoicing foundation
-- Run against the dedicated finaxis_einvoice database.
BEGIN;

CREATE EXTENSION IF NOT EXISTS pgcrypto;
CREATE SCHEMA IF NOT EXISTS einvoice;

CREATE TABLE IF NOT EXISTS einvoice.tenant (
    tenant_id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    tenant_code VARCHAR(50) NOT NULL UNIQUE,
    tenant_name VARCHAR(200) NOT NULL,
    email VARCHAR(200),
    country_code CHAR(2) NOT NULL DEFAULT 'AE',
    subscription_status VARCHAR(30) NOT NULL DEFAULT 'TRIAL',
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    modified_at TIMESTAMPTZ
);

CREATE TABLE IF NOT EXISTS einvoice.tenant_user (
    tenant_user_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    tenant_id UUID NOT NULL REFERENCES einvoice.tenant(tenant_id),
    external_user_id VARCHAR(100) NOT NULL,
    full_name VARCHAR(200),
    email VARCHAR(200) NOT NULL,
    role_code VARCHAR(50) NOT NULL,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    UNIQUE (tenant_id, external_user_id),
    UNIQUE (tenant_id, tenant_user_id)
);

CREATE TABLE IF NOT EXISTS einvoice.legal_entity (
    entity_id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    tenant_id UUID NOT NULL REFERENCES einvoice.tenant(tenant_id),
    entity_code VARCHAR(50) NOT NULL,
    legal_name VARCHAR(250) NOT NULL,
    trade_name VARCHAR(250),
    tin VARCHAR(50),
    trn VARCHAR(50),
    country_code CHAR(2) NOT NULL DEFAULT 'AE',
    currency_code CHAR(3) NOT NULL DEFAULT 'AED',
    address_line1 VARCHAR(250),
    address_line2 VARCHAR(250),
    city VARCHAR(100),
    emirate VARCHAR(100),
    postal_code VARCHAR(30),
    email VARCHAR(200),
    phone VARCHAR(50),
    is_vat_registered BOOLEAN NOT NULL DEFAULT FALSE,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    modified_at TIMESTAMPTZ,
    UNIQUE (tenant_id, entity_code),
    UNIQUE (tenant_id, entity_id)
);

CREATE TABLE IF NOT EXISTS einvoice.asp_provider (
    asp_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    asp_code VARCHAR(50) NOT NULL UNIQUE,
    asp_name VARCHAR(200) NOT NULL,
    api_base_url VARCHAR(500),
    documentation_url VARCHAR(500),
    supports_outgoing BOOLEAN NOT NULL DEFAULT TRUE,
    supports_incoming BOOLEAN NOT NULL DEFAULT TRUE,
    supports_credit_notes BOOLEAN NOT NULL DEFAULT TRUE,
    supports_webhooks BOOLEAN NOT NULL DEFAULT TRUE,
    is_accredited BOOLEAN NOT NULL DEFAULT FALSE,
    accreditation_status VARCHAR(30) NOT NULL DEFAULT 'PENDING',
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- One active provider assignment per legal entity; AR/AP use the same provider.
CREATE TABLE IF NOT EXISTS einvoice.asp_entity_config (
    config_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    tenant_id UUID NOT NULL,
    entity_id UUID NOT NULL,
    asp_id BIGINT NOT NULL REFERENCES einvoice.asp_provider(asp_id),
    environment VARCHAR(20) NOT NULL DEFAULT 'SANDBOX'
        CHECK (environment IN ('SANDBOX', 'PRODUCTION')),
    credential_secret_ref VARCHAR(500),
    api_key_secret_ref VARCHAR(500),
    participant_id VARCHAR(150),
    participant_scheme VARCHAR(30),
    onboarding_status VARCHAR(30) NOT NULL DEFAULT 'PENDING',
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    modified_at TIMESTAMPTZ,
    UNIQUE (entity_id),
    UNIQUE (tenant_id, entity_id, config_id),
    FOREIGN KEY (tenant_id, entity_id)
        REFERENCES einvoice.legal_entity(tenant_id, entity_id)
);

CREATE TABLE IF NOT EXISTS einvoice.entity_endpoint (
    endpoint_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    tenant_id UUID NOT NULL,
    entity_id UUID NOT NULL,
    participant_scheme VARCHAR(30) NOT NULL,
    participant_identifier VARCHAR(150) NOT NULL,
    registration_status VARCHAR(30) NOT NULL DEFAULT 'PENDING',
    valid_from TIMESTAMPTZ,
    valid_to TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    FOREIGN KEY (tenant_id, entity_id)
        REFERENCES einvoice.legal_entity(tenant_id, entity_id),
    UNIQUE (entity_id, participant_scheme, participant_identifier)
);

CREATE TABLE IF NOT EXISTS einvoice.invoice_sequence (
    sequence_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    tenant_id UUID NOT NULL,
    entity_id UUID NOT NULL,
    document_type VARCHAR(30) NOT NULL,
    financial_year VARCHAR(20) NOT NULL,
    prefix VARCHAR(30),
    next_number BIGINT NOT NULL DEFAULT 1 CHECK (next_number > 0),
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    FOREIGN KEY (tenant_id, entity_id)
        REFERENCES einvoice.legal_entity(tenant_id, entity_id),
    UNIQUE (entity_id, document_type, financial_year)
);

CREATE TABLE IF NOT EXISTS einvoice.document (
    document_id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    tenant_id UUID NOT NULL,
    entity_id UUID NOT NULL,
    document_number VARCHAR(100) NOT NULL,
    document_type VARCHAR(30) NOT NULL
        CHECK (document_type IN ('INVOICE','CREDIT_NOTE','DEBIT_NOTE','SELF_BILLED_INVOICE')),
    direction VARCHAR(10) NOT NULL CHECK (direction IN ('OUTGOING','INCOMING')),
    issue_date DATE NOT NULL,
    due_date DATE,
    currency_code CHAR(3) NOT NULL DEFAULT 'AED',
    supplier_name VARCHAR(250),
    supplier_tin VARCHAR(50),
    supplier_trn VARCHAR(50),
    buyer_name VARCHAR(250),
    buyer_tin VARCHAR(50),
    buyer_trn VARCHAR(50),
    buyer_endpoint_id VARCHAR(150),
    buyer_endpoint_scheme VARCHAR(30),
    subtotal NUMERIC(19,4) NOT NULL DEFAULT 0,
    discount_amount NUMERIC(19,4) NOT NULL DEFAULT 0,
    taxable_amount NUMERIC(19,4) NOT NULL DEFAULT 0,
    tax_amount NUMERIC(19,4) NOT NULL DEFAULT 0,
    total_amount NUMERIC(19,4) NOT NULL DEFAULT 0,
    amount_paid NUMERIC(19,4) NOT NULL DEFAULT 0,
    amount_due NUMERIC(19,4) NOT NULL DEFAULT 0,
    document_status VARCHAR(30) NOT NULL DEFAULT 'DRAFT',
    original_document_id UUID,
    external_reference VARCHAR(150),
    xml_storage_key VARCHAR(1000),
    pdf_storage_key VARCHAR(1000),
    created_by VARCHAR(100),
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    modified_at TIMESTAMPTZ,
    FOREIGN KEY (tenant_id, entity_id)
        REFERENCES einvoice.legal_entity(tenant_id, entity_id),
    FOREIGN KEY (tenant_id, entity_id, original_document_id)
        REFERENCES einvoice.document(tenant_id, entity_id, document_id),
    UNIQUE (entity_id, document_type, document_number),
    UNIQUE (tenant_id, entity_id, document_id)
);

CREATE TABLE IF NOT EXISTS einvoice.document_line (
    line_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    tenant_id UUID NOT NULL,
    entity_id UUID NOT NULL,
    document_id UUID NOT NULL,
    line_number INTEGER NOT NULL,
    item_code VARCHAR(100),
    description VARCHAR(1000) NOT NULL,
    quantity NUMERIC(19,6) NOT NULL DEFAULT 1,
    unit_code VARCHAR(30),
    unit_price NUMERIC(19,6) NOT NULL DEFAULT 0,
    discount_amount NUMERIC(19,4) NOT NULL DEFAULT 0,
    line_extension_amount NUMERIC(19,4) NOT NULL DEFAULT 0,
    tax_category VARCHAR(30),
    tax_rate NUMERIC(9,4) NOT NULL DEFAULT 0,
    tax_amount NUMERIC(19,4) NOT NULL DEFAULT 0,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    FOREIGN KEY (tenant_id, entity_id, document_id)
        REFERENCES einvoice.document(tenant_id, entity_id, document_id),
    UNIQUE (document_id, line_number)
);

CREATE TABLE IF NOT EXISTS einvoice.document_tax (
    tax_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    tenant_id UUID NOT NULL,
    entity_id UUID NOT NULL,
    document_id UUID NOT NULL,
    tax_category_code VARCHAR(30) NOT NULL,
    tax_rate NUMERIC(9,4) NOT NULL DEFAULT 0,
    taxable_amount NUMERIC(19,4) NOT NULL DEFAULT 0,
    tax_amount NUMERIC(19,4) NOT NULL DEFAULT 0,
    exemption_reason_code VARCHAR(50),
    exemption_reason VARCHAR(500),
    FOREIGN KEY (tenant_id, entity_id, document_id)
        REFERENCES einvoice.document(tenant_id, entity_id, document_id)
);

CREATE TABLE IF NOT EXISTS einvoice.document_reference (
    reference_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    tenant_id UUID NOT NULL,
    entity_id UUID NOT NULL,
    document_id UUID NOT NULL,
    reference_type VARCHAR(40) NOT NULL,
    referenced_document_id UUID,
    external_document_number VARCHAR(100),
    reference_date DATE,
    FOREIGN KEY (tenant_id, entity_id, document_id)
        REFERENCES einvoice.document(tenant_id, entity_id, document_id),
    FOREIGN KEY (tenant_id, entity_id, referenced_document_id)
        REFERENCES einvoice.document(tenant_id, entity_id, document_id)
);

CREATE TABLE IF NOT EXISTS einvoice.submission (
    submission_id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    tenant_id UUID NOT NULL,
    entity_id UUID NOT NULL,
    document_id UUID NOT NULL,
    asp_id BIGINT NOT NULL REFERENCES einvoice.asp_provider(asp_id),
    attempt_number INTEGER NOT NULL DEFAULT 1,
    idempotency_key VARCHAR(200) NOT NULL,
    asp_reference VARCHAR(200),
    submission_status VARCHAR(30) NOT NULL DEFAULT 'QUEUED',
    exchange_status VARCHAR(30) NOT NULL DEFAULT 'PENDING',
    reporting_status VARCHAR(30) NOT NULL DEFAULT 'PENDING',
    request_storage_key VARCHAR(1000),
    response_storage_key VARCHAR(1000),
    error_code VARCHAR(100),
    error_message TEXT,
    submitted_at TIMESTAMPTZ,
    completed_at TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    FOREIGN KEY (tenant_id, entity_id, document_id)
        REFERENCES einvoice.document(tenant_id, entity_id, document_id),
    UNIQUE (document_id, attempt_number),
    UNIQUE (asp_id, idempotency_key)
);

CREATE TABLE IF NOT EXISTS einvoice.status_history (
    history_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    tenant_id UUID NOT NULL,
    entity_id UUID NOT NULL,
    document_id UUID NOT NULL,
    submission_id UUID REFERENCES einvoice.submission(submission_id),
    status_type VARCHAR(30) NOT NULL,
    old_status VARCHAR(30),
    new_status VARCHAR(30) NOT NULL,
    response_code VARCHAR(100),
    response_message TEXT,
    source VARCHAR(30) NOT NULL,
    occurred_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    FOREIGN KEY (tenant_id, entity_id, document_id)
        REFERENCES einvoice.document(tenant_id, entity_id, document_id)
);

CREATE TABLE IF NOT EXISTS einvoice.submission_queue (
    queue_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    tenant_id UUID NOT NULL,
    entity_id UUID NOT NULL,
    document_id UUID NOT NULL,
    operation VARCHAR(40) NOT NULL,
    queue_status VARCHAR(20) NOT NULL DEFAULT 'PENDING',
    retry_count INTEGER NOT NULL DEFAULT 0,
    max_retries INTEGER NOT NULL DEFAULT 5,
    next_retry_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    locked_at TIMESTAMPTZ,
    locked_by VARCHAR(100),
    last_error TEXT,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    FOREIGN KEY (tenant_id, entity_id, document_id)
        REFERENCES einvoice.document(tenant_id, entity_id, document_id),
    UNIQUE (document_id, operation)
);

CREATE TABLE IF NOT EXISTS einvoice.webhook_event (
    webhook_id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    tenant_id UUID NOT NULL,
    entity_id UUID NOT NULL,
    asp_id BIGINT NOT NULL REFERENCES einvoice.asp_provider(asp_id),
    event_id VARCHAR(200) NOT NULL,
    event_type VARCHAR(100) NOT NULL,
    payload_storage_key VARCHAR(1000),
    processing_status VARCHAR(30) NOT NULL DEFAULT 'RECEIVED',
    received_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    processed_at TIMESTAMPTZ,
    FOREIGN KEY (tenant_id, entity_id)
        REFERENCES einvoice.legal_entity(tenant_id, entity_id),
    UNIQUE (asp_id, event_id)
);

CREATE TABLE IF NOT EXISTS einvoice.audit_log (
    audit_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    tenant_id UUID NOT NULL REFERENCES einvoice.tenant(tenant_id),
    entity_id UUID,
    user_id VARCHAR(100),
    action VARCHAR(100) NOT NULL,
    entity_type VARCHAR(100),
    record_id VARCHAR(100),
    ip_address INET,
    details JSONB,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    FOREIGN KEY (tenant_id, entity_id)
        REFERENCES einvoice.legal_entity(tenant_id, entity_id)
);

CREATE INDEX IF NOT EXISTS ix_legal_entity_tenant
    ON einvoice.legal_entity(tenant_id);
CREATE INDEX IF NOT EXISTS ix_asp_config_tenant
    ON einvoice.asp_entity_config(tenant_id, entity_id);
CREATE INDEX IF NOT EXISTS ix_document_tenant_date
    ON einvoice.document(tenant_id, entity_id, issue_date DESC);
CREATE INDEX IF NOT EXISTS ix_document_status
    ON einvoice.document(tenant_id, document_status);
CREATE INDEX IF NOT EXISTS ix_document_direction
    ON einvoice.document(tenant_id, direction);
CREATE INDEX IF NOT EXISTS ix_submission_pending
    ON einvoice.submission(submission_status, created_at);
CREATE INDEX IF NOT EXISTS ix_submission_asp_reference
    ON einvoice.submission(asp_id, asp_reference);
CREATE INDEX IF NOT EXISTS ix_status_history_document
    ON einvoice.status_history(document_id, occurred_at DESC);
CREATE INDEX IF NOT EXISTS ix_submission_queue_ready
    ON einvoice.submission_queue(queue_status, next_retry_at);
CREATE INDEX IF NOT EXISTS ix_audit_tenant_date
    ON einvoice.audit_log(tenant_id, created_at DESC);

-- Development placeholders only. Replace with verified accredited ASP records.
INSERT INTO einvoice.asp_provider
    (asp_code, asp_name, is_accredited, accreditation_status)
VALUES
    ('ASP_A', 'Placeholder Provider A', FALSE, 'PENDING'),
    ('ASP_B', 'Placeholder Provider B', FALSE, 'PENDING'),
    ('ASP_C', 'Placeholder Provider C', FALSE, 'PENDING')
ON CONFLICT (asp_code) DO NOTHING;

COMMIT;
