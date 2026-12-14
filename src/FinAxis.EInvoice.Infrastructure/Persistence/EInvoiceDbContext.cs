using FinAxis.EInvoice.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinAxis.EInvoice.Infrastructure.Persistence;

public sealed class EInvoiceDbContext(DbContextOptions<EInvoiceDbContext> options)
    : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<LegalEntity> LegalEntities => Set<LegalEntity>();
    public DbSet<EInvoiceDocument> Documents => Set<EInvoiceDocument>();
    public DbSet<EInvoiceDocumentLine> DocumentLines => Set<EInvoiceDocumentLine>();
    public DbSet<AspProvider> AspProviders => Set<AspProvider>();
    public DbSet<AspEntityConfig> AspEntityConfigs => Set<AspEntityConfig>();
    public DbSet<EntityEndpoint> EntityEndpoints => Set<EntityEndpoint>();
    public DbSet<InvoiceSequence> InvoiceSequences => Set<InvoiceSequence>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<LegalEntity>().ToTable("legal_entity", "public");
        modelBuilder.Entity<EInvoiceDocument>().ToTable("einvoice_document", "public");
        modelBuilder.Entity<EInvoiceDocumentLine>().ToTable("einvoice_document_line", "public");
        modelBuilder.Entity<AspProvider>().ToTable("asp_provider", "public");
        modelBuilder.Entity<AspEntityConfig>().ToTable("asp_entity_config", "public");
        modelBuilder.Entity<EntityEndpoint>().ToTable("entity_endpoint", "public");
        modelBuilder.Entity<InvoiceSequence>().ToTable("invoice_sequence", "public");

        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.ToTable("tenant", "public");

            entity.HasKey(e => e.TenantId);

            entity.Property(e => e.TenantId)
                .HasColumnName("tenant_id");

            entity.Property(e => e.TenantCode)
                .HasColumnName("tenant_code")
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(e => e.TenantCode)
                .IsUnique()
                .HasDatabaseName("ix_einvoice_tenant_code");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users", "public");

            entity.HasKey(e => e.UserId);

            entity.Property(e => e.UserId)
                .HasColumnName("user_id")
                .UseIdentityColumn();

            entity.Property(e => e.TenantId)
    .HasColumnName("tenant_id")
    .HasMaxLength(100)
    .IsRequired();

            entity.Property(e => e.Username)
                .HasColumnName("username")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.FullName)
                .HasColumnName("full_name")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(e => e.Email)
                .HasColumnName("email")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(e => e.PasswordHash)
                .HasColumnName("password_hash")
                .IsRequired();

            entity.Property(e => e.Role)
                .HasColumnName("role")
                .HasMaxLength(50)
                .HasDefaultValue("User")
                .IsRequired();

            entity.Property(e => e.IsActive)
                .HasColumnName("is_active")
                .HasDefaultValue(true)
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            entity.HasIndex(e => e.TenantId)
                .HasDatabaseName("ix_users_tenant_id");

            entity.HasIndex(e => e.Username)
                .IsUnique()
                .HasDatabaseName("ix_users_username");

            entity.HasIndex(e => e.Email)
                .IsUnique()
                .HasDatabaseName("ix_users_email");

            entity.HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AspEntityConfig>().HasIndex(x => x.EntityId).IsUnique();
        modelBuilder.Entity<EntityEndpoint>().HasIndex(x => new { x.EntityId, x.ParticipantScheme, x.ParticipantIdentifier }).IsUnique();
        modelBuilder.Entity<InvoiceSequence>().HasIndex(x => new { x.EntityId, x.DocumentType, x.FinancialYear }).IsUnique();

        modelBuilder.Entity<LegalEntity>()
            .HasAlternateKey(x => new { x.TenantId, x.EntityId });

        modelBuilder.Entity<EInvoiceDocument>()
            .HasAlternateKey(x => new { x.TenantId, x.EntityId, x.DocumentId });

        modelBuilder.Entity<EInvoiceDocument>()
            .HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(x => new { x.TenantId, x.EntityId, x.DocumentId })
            .HasPrincipalKey(x => new { x.TenantId, x.EntityId, x.DocumentId });

        modelBuilder.Entity<EInvoiceDocument>().Property(x => x.Subtotal).HasPrecision(19, 4);
        modelBuilder.Entity<EInvoiceDocument>().Property(x => x.TaxAmount).HasPrecision(19, 4);
        modelBuilder.Entity<EInvoiceDocument>().Property(x => x.TotalAmount).HasPrecision(19, 4);
        modelBuilder.Entity<EInvoiceDocumentLine>().Property(x => x.Quantity).HasPrecision(19, 6);
        modelBuilder.Entity<EInvoiceDocumentLine>().Property(x => x.UnitPrice).HasPrecision(19, 6);
    }
}