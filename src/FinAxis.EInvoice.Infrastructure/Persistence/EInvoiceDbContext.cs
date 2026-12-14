using FinAxis.EInvoice.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinAxis.EInvoice.Infrastructure.Persistence;

public sealed class EInvoiceDbContext(DbContextOptions<EInvoiceDbContext> options)
    : DbContext(options)
{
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
