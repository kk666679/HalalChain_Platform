using HalalChain.Domain.Blockchain;
using HalalChain.Domain.Catalog;
using HalalChain.Domain.Commerce;
using HalalChain.Domain.Common;
using HalalChain.Domain.Halal;
using HalalChain.Domain.Vendors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace HalalChain.Marketplace.Data;

/// <summary>
/// Platform database context for HalalChain Marketplace.
/// Provider-aware: PostgreSQL (production) and SQLite (local dev fallback).
/// </summary>
public class PlatformDbContext : DbContext
{
    public PlatformDbContext(DbContextOptions<PlatformDbContext> options)
        : base(options)
    {
    }

    #region Catalog Domain
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<ProductVariant> ProductVariants { get; set; } = null!;
    public DbSet<ProductMediaAsset> ProductMediaAssets { get; set; } = null!;
    public DbSet<ProductAttributeValue> ProductAttributeValues { get; set; } = null!;
    public DbSet<ProductAttribute> ProductAttributes { get; set; } = null!;
    public DbSet<ProductEmbedding> ProductEmbeddings { get; set; } = null!;
    public DbSet<ProductSustainability> ProductSustainabilities { get; set; } = null!;
    public DbSet<DynamicPricingRule> DynamicPricingRules { get; set; } = null!;
    public DbSet<Brand> Brands { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Department> Departments { get; set; } = null!;
    public DbSet<TaxonomyCategory> TaxonomyCategories { get; set; } = null!;
    public DbSet<Subcategory> Subcategories { get; set; } = null!;
    public DbSet<ProductType> ProductTypes { get; set; } = null!;
    public DbSet<CertificationBody> CertificationBodies { get; set; } = null!;
    public DbSet<Facility> Facilities { get; set; } = null!;
    public DbSet<Country> Countries { get; set; } = null!;
    #endregion

    #region Halal Domain
    public DbSet<Certificate> Certificates { get; set; } = null!;
    public DbSet<HalalVerification> HalalVerifications { get; set; } = null!;
    public DbSet<VerificationEvidence> VerificationEvidences { get; set; } = null!;
    public DbSet<VerificationAudit> VerificationAudits { get; set; } = null!;
    #endregion

    #region Commerce Domain
    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<VendorOrder> VendorOrders { get; set; } = null!;
    public DbSet<OrderItem> OrderItems { get; set; } = null!;
    public DbSet<CartItem> CartItems { get; set; } = null!;
    public DbSet<WishlistItem> WishlistItems { get; set; } = null!;
    #endregion

    #region Vendors Domain
    public DbSet<Vendor> Vendors { get; set; } = null!;
    #endregion

    #region Blockchain Domain
    public DbSet<ChainTxOutbox> ChainTxOutboxes { get; set; } = null!;
    public DbSet<SupplierOnChain> SuppliersOnChain { get; set; } = null!;
    public DbSet<ProductOnChain> ProductsOnChain { get; set; } = null!;
    public DbSet<CertificateOnChain> CertificatesOnChain { get; set; } = null!;
    public DbSet<TraceabilityEventOnChain> TraceabilityEventsOnChain { get; set; } = null!;
    #endregion

    #region Common Domain
    public DbSet<OutboxMessage> OutboxMessages { get; set; } = null!;
    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var isPg = Database.IsNpgsql();

        ConfigureProduct(modelBuilder, isPg);
        ConfigureProductVariant(modelBuilder, isPg);
        ConfigureProductMediaAsset(modelBuilder);
        ConfigureProductAttribute(modelBuilder);
        ConfigureProductAttributeValue(modelBuilder);
        ConfigureProductEmbedding(modelBuilder, isPg);
        ConfigureProductSustainability(modelBuilder);
        ConfigureBrand(modelBuilder);
        ConfigureCategory(modelBuilder);
        ConfigureTaxonomy(modelBuilder);
        ConfigureDynamicPricingRule(modelBuilder, isPg);
        ConfigureCertificationBody(modelBuilder);
        ConfigureFacility(modelBuilder);
        ConfigureCountry(modelBuilder);

        ConfigureCertificate(modelBuilder);
        ConfigureHalalVerification(modelBuilder);
        ConfigureVerificationEvidence(modelBuilder);
        ConfigureVerificationAudit(modelBuilder);

        ConfigureOrder(modelBuilder);
        ConfigureVendorOrder(modelBuilder);
        ConfigureOrderItem(modelBuilder);
        ConfigureCartItem(modelBuilder);
        ConfigureWishlistItem(modelBuilder);

        ConfigureVendor(modelBuilder);

        ConfigureChainTxOutbox(modelBuilder);
        ConfigureSupplierOnChain(modelBuilder);
        ConfigureProductOnChain(modelBuilder);
        ConfigureCertificateOnChain(modelBuilder);
        ConfigureTraceabilityEventOnChain(modelBuilder);

        ConfigureOutboxMessage(modelBuilder);
    }
    private static void ConfigureProduct(ModelBuilder modelBuilder, bool isPg)
    {
        var entity = modelBuilder.Entity<Product>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
        entity.Property(e => e.Slug).IsRequired().HasMaxLength(500);
        entity.Property(e => e.Description).HasMaxLength(2000);
        entity.Property(e => e.ShortDescription).HasMaxLength(500);
        entity.Property(e => e.Keywords).HasMaxLength(500);
        entity.Property(e => e.Origin).HasMaxLength(500);
        entity.Property(e => e.Currency).IsRequired().HasMaxLength(3).HasDefaultValue("MYR");
        entity.Property(e => e.AllergenWarnings).HasMaxLength(1000);
        entity.Property(e => e.RecommendationReason).HasMaxLength(500);
        entity.Property(e => e.ConcurrencyStamp).IsConcurrencyToken().HasMaxLength(36);
        entity.Property(e => e.Price).HasPrecision(18, 2);
        entity.Property(e => e.CompareAtPrice).HasPrecision(18, 2);

        entity.Property(e => e.HalalProfile)
            .HasConversion(HalalProfileJsonConverter.Instance)
            .Metadata.SetValueComparer(HalalProfileValueComparer.Instance);
        if (isPg) entity.Property(e => e.HalalProfile).HasColumnType("jsonb");

        entity.Property(e => e.SecondaryCategories)
            .HasConversion(GuidListJsonConverter.Instance)
            .Metadata.SetValueComparer(GuidListValueComparer.Instance);
        if (isPg) entity.Property(e => e.SecondaryCategories).HasColumnType("jsonb");

        entity.Property(e => e.Tags)
            .HasConversion(StringListJsonConverter.Instance)
            .Metadata.SetValueComparer(StringListValueComparer.Instance);
        if (isPg) entity.Property(e => e.Tags).HasColumnType("jsonb");

        entity.Property(e => e.Ingredients)
            .HasConversion(StringListJsonConverter.Instance)
            .Metadata.SetValueComparer(StringListValueComparer.Instance);
        if (isPg) entity.Property(e => e.Ingredients).HasColumnType("jsonb");

        entity.HasOne(e => e.Vendor).WithMany(v => v.Products).HasForeignKey(e => e.VendorId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.Brand).WithMany().HasForeignKey(e => e.BrandId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne(e => e.ProductType).WithMany().HasForeignKey(e => e.ProductTypeId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.Category).WithMany(c => c.Products).HasForeignKey(e => e.CategoryId).OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(e => e.Variants).WithOne().HasForeignKey(e => e.ProductId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.MediaAssets).WithOne().HasForeignKey(e => e.ProductId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.Attributes).WithOne().HasForeignKey(e => e.ProductId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.Certificates).WithOne().HasForeignKey(e => e.ProductId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.Verifications).WithOne().HasForeignKey(e => e.ProductId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.CartItems).WithOne().HasForeignKey(e => e.ProductId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.OrderItems).WithOne().HasForeignKey(e => e.ProductId).OnDelete(DeleteBehavior.Restrict);
        entity.HasMany(e => e.WishlistItems).WithOne().HasForeignKey(e => e.ProductId).OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(e => e.Slug).IsUnique();
        entity.HasIndex(e => e.VendorId);
        entity.HasIndex(e => e.ProductTypeId);
        entity.HasIndex(e => e.IsSearchIndexed);
        entity.HasIndex(e => e.UpdatedAt);
        entity.HasIndex(e => new { e.ProductTypeId, e.Price });
        if (isPg)
        {
            entity.HasIndex(e => e.HalalProfile).HasMethod("gin").HasDatabaseName("IX_Products_HalalProfile_GIN");
        }
    }
    private static void ConfigureProductVariant(ModelBuilder modelBuilder, bool isPg)
    {
        var entity = modelBuilder.Entity<ProductVariant>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.Sku).IsRequired().HasMaxLength(100);
        entity.Property(e => e.Barcode).HasMaxLength(100);
        entity.Property(e => e.Name).IsRequired().HasMaxLength(500);
        entity.Property(e => e.VariantAttributes).HasMaxLength(1000);
        entity.Property(e => e.Currency).IsRequired().HasMaxLength(3).HasDefaultValue("MYR");
        entity.Property(e => e.NetUnit).HasMaxLength(50);
        entity.Property(e => e.Price).HasPrecision(18, 2);
        entity.Property(e => e.CompareAtPrice).HasPrecision(18, 2);

        entity.Property(e => e.WholesaleTiers)
            .HasConversion(WholesaleTiersJsonConverter.Instance)
            .Metadata.SetValueComparer(WholesaleTiersValueComparer.Instance);
        if (isPg) entity.Property(e => e.WholesaleTiers).HasColumnType("jsonb");

        entity.HasIndex(e => e.Sku).IsUnique();
        entity.HasIndex(e => e.ProductId);
        entity.HasIndex(e => e.Barcode);
    }

    private static void ConfigureProductMediaAsset(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<ProductMediaAsset>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.Url).IsRequired().HasMaxLength(500);
        entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
        entity.Property(e => e.AltText).HasMaxLength(500);
        entity.Property(e => e.Caption).HasMaxLength(500);
        entity.Property(e => e.BlurHash).HasMaxLength(100);
        entity.Property(e => e.VideoThumbnailUrl).HasMaxLength(500);
        entity.Property(e => e.VideoTranscript).HasMaxLength(5000);
        entity.Property(e => e.Attribution).HasMaxLength(500);
        entity.HasIndex(e => e.ProductId);
    }

    private static void ConfigureProductAttribute(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<ProductAttribute>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
        entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Unit).HasMaxLength(50);
        entity.Property(e => e.OptionValues)
            .HasConversion(StringListJsonConverter.Instance)
            .Metadata.SetValueComparer(StringListValueComparer.Instance);
    }

    private static void ConfigureProductAttributeValue(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<ProductAttributeValue>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.Value).IsRequired().HasMaxLength(500);
        entity.HasOne<ProductAttribute>().WithMany().HasForeignKey(e => e.AttributeId).OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => e.ProductId);
        entity.HasIndex(e => e.AttributeId);
    }

    private static void ConfigureProductEmbedding(ModelBuilder modelBuilder, bool isPg)
    {
        var entity = modelBuilder.Entity<ProductEmbedding>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.Model).IsRequired().HasMaxLength(100);
        if (isPg)
        {
            entity.Property(e => e.Embedding).HasColumnType("real[]");
        }
        else
        {
            entity.Property(e => e.Embedding)
                .HasConversion(FloatArrayJsonConverter.Instance)
                .Metadata.SetValueComparer(FloatArrayValueComparer.Instance);
        }
        entity.HasIndex(e => e.ProductId).IsUnique();
    }

    private static void ConfigureProductSustainability(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<ProductSustainability>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.PackagingMaterial).HasMaxLength(200);
        entity.Property(e => e.SustainabilityReportUrl).HasMaxLength(500);
        entity.Property(e => e.Certifications)
            .HasConversion(StringListJsonConverter.Instance)
            .Metadata.SetValueComparer(StringListValueComparer.Instance);
        entity.HasIndex(e => e.ProductId).IsUnique();
    }
    private static void ConfigureBrand(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Brand>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
        entity.Property(e => e.Slug).IsRequired().HasMaxLength(255);
        entity.Property(e => e.LogoUrl).HasMaxLength(500);
        entity.Property(e => e.Description).HasMaxLength(2000);
        entity.Property(e => e.CountryOfOrigin).HasMaxLength(2);
        entity.Property(e => e.WebsiteUrl).HasMaxLength(500);
        entity.HasIndex(e => e.Slug).IsUnique();
    }

    private static void ConfigureCategory(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Category>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
        entity.Property(e => e.Slug).IsRequired().HasMaxLength(255);
        entity.HasOne(c => c.Parent).WithMany(c => c.Children).HasForeignKey(e => e.ParentId).OnDelete(DeleteBehavior.Restrict);
        entity.HasMany(e => e.Products).WithOne().HasForeignKey(e => e.CategoryId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => e.Slug);
    }

    private static void ConfigureTaxonomy(ModelBuilder modelBuilder)
    {
        var dept = modelBuilder.Entity<Department>();
        dept.HasKey(e => e.Id);
        dept.Property(e => e.Id).ValueGeneratedNever();
        dept.Property(e => e.Name).IsRequired().HasMaxLength(255);
        dept.Property(e => e.Slug).IsRequired().HasMaxLength(255);
        dept.Property(e => e.Description).HasMaxLength(1000);
        dept.Property(e => e.IconClass).HasMaxLength(100);
        dept.Property(e => e.HeroImageUrl).HasMaxLength(500);
        dept.HasIndex(e => e.Slug).IsUnique();
        dept.HasMany(e => e.Categories).WithOne(tc => tc.Department).HasForeignKey(tc => tc.DepartmentId).OnDelete(DeleteBehavior.Cascade);

        var taxCat = modelBuilder.Entity<TaxonomyCategory>();
        taxCat.ToTable("TaxonomyCategories");
        taxCat.HasKey(e => e.Id);
        taxCat.Property(e => e.Id).ValueGeneratedNever();
        taxCat.Property(e => e.Name).IsRequired().HasMaxLength(255);
        taxCat.Property(e => e.Slug).IsRequired().HasMaxLength(255);
        taxCat.Property(e => e.Description).HasMaxLength(1000);
        taxCat.Property(e => e.IconClass).HasMaxLength(100);
        taxCat.HasIndex(e => new { e.DepartmentId, e.Slug }).IsUnique();
        taxCat.HasMany(e => e.Subcategories).WithOne(s => s.Category).HasForeignKey(s => s.CategoryId).OnDelete(DeleteBehavior.Cascade);

        var subCat = modelBuilder.Entity<Subcategory>();
        subCat.ToTable("TaxonomySubcategories");
        subCat.HasKey(e => e.Id);
        subCat.Property(e => e.Id).ValueGeneratedNever();
        subCat.Property(e => e.Name).IsRequired().HasMaxLength(255);
        subCat.Property(e => e.Slug).IsRequired().HasMaxLength(255);
        subCat.Property(e => e.Description).HasMaxLength(1000);
        subCat.HasIndex(e => new { e.CategoryId, e.Slug }).IsUnique();
        subCat.HasMany(e => e.ProductTypes).WithOne(pt => pt.Subcategory).HasForeignKey(pt => pt.SubcategoryId).OnDelete(DeleteBehavior.Cascade);

        var pt = modelBuilder.Entity<ProductType>();
        pt.ToTable("TaxonomyProductTypes");
        pt.HasKey(e => e.Id);
        pt.Property(e => e.Id).ValueGeneratedNever();
        pt.Property(e => e.Name).IsRequired().HasMaxLength(255);
        pt.Property(e => e.Slug).IsRequired().HasMaxLength(255);
        pt.Property(e => e.Description).HasMaxLength(1000);
        pt.Property(e => e.PathSlug).HasMaxLength(500);
        pt.HasIndex(e => new { e.SubcategoryId, e.Slug }).IsUnique();
        pt.HasIndex(e => e.PathSlug);
    }

    private static void ConfigureDynamicPricingRule(ModelBuilder modelBuilder, bool isPg)
    {
        var entity = modelBuilder.Entity<DynamicPricingRule>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
        entity.Property(e => e.Description).HasMaxLength(1000);
        entity.Property(e => e.RuleType).IsRequired().HasMaxLength(50);
        entity.Property(e => e.AdjustmentType).IsRequired().HasMaxLength(50);
        entity.Property(e => e.PriceAdjustment).HasPrecision(18, 4);
        entity.Property(e => e.ProductIds)
            .HasConversion(GuidListJsonConverter.Instance)
            .Metadata.SetValueComparer(GuidListValueComparer.Instance);
        if (isPg) entity.Property(e => e.ProductIds).HasColumnType("jsonb");
        entity.Property(e => e.Conditions);
        if (isPg) entity.Property(e => e.Conditions).HasColumnType("jsonb");
        entity.Property(e => e.CustomerSegments)
            .HasConversion(StringListNullableJsonConverter.Instance)
            .Metadata.SetValueComparer(StringListNullableValueComparer.Instance);
        if (isPg) entity.Property(e => e.CustomerSegments).HasColumnType("jsonb");
        entity.HasIndex(e => e.VendorId);
        entity.HasIndex(e => e.IsActive);
    }

    private static void ConfigureCertificationBody(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<CertificationBody>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
        entity.Property(e => e.Slug).IsRequired().HasMaxLength(255);
        entity.Property(e => e.Country).IsRequired().HasMaxLength(2);
        entity.HasIndex(e => e.Slug).IsUnique();
        entity.HasIndex(e => e.Country);
    }

    private static void ConfigureFacility(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Facility>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
        entity.Property(e => e.Address).HasMaxLength(500);
        entity.Property(e => e.City).IsRequired().HasMaxLength(255);
        entity.Property(e => e.Country).IsRequired().HasMaxLength(2);
        entity.Property(e => e.CertificationBodyIds)
            .HasConversion(GuidListJsonConverter.Instance)
            .Metadata.SetValueComparer(GuidListValueComparer.Instance);
        entity.HasIndex(e => new { e.VendorId, e.Country });
    }

    private static void ConfigureCountry(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Country>();
        entity.HasKey(e => e.Iso2);
        entity.Property(e => e.Iso2).IsRequired().HasMaxLength(2);
        entity.Property(e => e.Iso3).IsRequired().HasMaxLength(3);
        entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
        entity.Property(e => e.Region).HasMaxLength(255);
        entity.HasIndex(e => e.Iso3).IsUnique();
        entity.HasIndex(e => e.Name);
    }
    private static void ConfigureCertificate(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Certificate>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.CertificateNumber).IsRequired().HasMaxLength(100);
        entity.Property(e => e.CertificationBody).IsRequired().HasMaxLength(255);
        entity.Property(e => e.Jurisdiction).IsRequired().HasMaxLength(2).HasDefaultValue("MY");
        entity.Property(e => e.Status).HasConversion<string>().IsRequired().HasMaxLength(50);
        entity.Property(e => e.Scope).HasMaxLength(500);
        entity.Property(e => e.ConcurrencyStamp).IsConcurrencyToken().HasMaxLength(36);
        entity.HasIndex(e => e.ProductId);
        entity.HasIndex(e => e.CertificateNumber).IsUnique();
        entity.HasIndex(e => e.Status);
        entity.HasIndex(e => e.ExpiryDate);
    }

    private static void ConfigureHalalVerification(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<HalalVerification>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.ComplianceStatus).HasConversion<string>().IsRequired().HasMaxLength(50);
        entity.Property(e => e.PolicyVersion).IsRequired().HasMaxLength(50).HasDefaultValue("MY-v3");
        entity.Property(e => e.Jurisdiction).IsRequired().HasMaxLength(2).HasDefaultValue("MY");
        entity.Property(e => e.ConcurrencyStamp).IsConcurrencyToken().HasMaxLength(36);

        entity.Property(e => e.ReasonCodes)
            .HasConversion(StringArrayJsonConverter.Instance)
            .Metadata.SetValueComparer(StringArrayValueComparer.Instance);
        entity.Property(e => e.MissingEvidence)
            .HasConversion(StringArrayJsonConverter.Instance)
            .Metadata.SetValueComparer(StringArrayValueComparer.Instance);

        entity.HasMany(e => e.Evidences).WithOne().HasForeignKey(e => e.VerificationId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.Audits).WithOne().HasForeignKey(e => e.VerificationId).OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(e => e.ProductId);
        entity.HasIndex(e => e.ComplianceStatus);
        entity.HasIndex(e => e.VerifiedAt);
    }

    private static void ConfigureVerificationEvidence(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<VerificationEvidence>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.EvidenceType).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Source).IsRequired().HasMaxLength(500);
        entity.HasIndex(e => e.VerificationId);
    }

    private static void ConfigureVerificationAudit(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<VerificationAudit>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.Action).IsRequired().HasMaxLength(100);
        entity.Property(e => e.Actor).IsRequired().HasMaxLength(255);
        entity.Property(e => e.Notes).HasMaxLength(2000);
        entity.HasIndex(e => e.VerificationId);
        entity.HasIndex(e => e.OccurredAt);
    }
    private static void ConfigureOrder(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Order>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.Status).HasConversion<string>().IsRequired().HasMaxLength(50);
        entity.Property(e => e.Currency).IsRequired().HasMaxLength(3).HasDefaultValue("MYR");
        entity.Property(e => e.ShippingAddress).HasMaxLength(1000);
        entity.Property(e => e.PaymentToken).HasMaxLength(500);
        entity.Property(e => e.Total).HasPrecision(18, 2);
        entity.HasMany(e => e.VendorOrders).WithOne(vo => vo.Order).HasForeignKey(e => e.OrderId).OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => e.CustomerId);
        entity.HasIndex(e => e.CreatedAt);
        entity.HasIndex(e => e.Status);
    }

    private static void ConfigureVendorOrder(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<VendorOrder>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.Status).HasConversion<string>().IsRequired().HasMaxLength(50);
        entity.Property(e => e.Currency).IsRequired().HasMaxLength(3).HasDefaultValue("MYR");
        entity.Property(e => e.TrackingNumber).HasMaxLength(100);
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.HasOne(e => e.Order).WithMany(o => o.VendorOrders).HasForeignKey(e => e.OrderId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.Vendor).WithMany(v => v.VendorOrders).HasForeignKey(e => e.VendorId).OnDelete(DeleteBehavior.Restrict);
        entity.HasMany(e => e.Items).WithOne(i => i.VendorOrder).HasForeignKey(e => e.VendorOrderId).OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => e.VendorId);
        entity.HasIndex(e => e.OrderId);
        entity.HasIndex(e => e.Status);
    }

    private static void ConfigureOrderItem(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<OrderItem>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.Currency).IsRequired().HasMaxLength(3).HasDefaultValue("MYR");
        entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
        entity.HasOne(e => e.Product).WithMany(p => p.OrderItems).HasForeignKey(e => e.ProductId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => e.VendorOrderId);
        entity.HasIndex(e => e.ProductId);
    }

    private static void ConfigureCartItem(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<CartItem>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.HasOne(e => e.Product).WithMany(p => p.CartItems).HasForeignKey(e => e.ProductId).OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => e.CustomerId);
        entity.HasIndex(e => new { e.CustomerId, e.ProductId }).IsUnique();
    }

    private static void ConfigureWishlistItem(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<WishlistItem>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.HasOne(e => e.Product).WithMany(p => p.WishlistItems).HasForeignKey(e => e.ProductId).OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => e.CustomerId);
        entity.HasIndex(e => new { e.CustomerId, e.ProductId }).IsUnique();
    }

    private static void ConfigureVendor(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Vendor>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
        entity.Property(e => e.Slug).IsRequired().HasMaxLength(255);
        entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Country).HasMaxLength(2);
        entity.Property(e => e.ConcurrencyStamp).IsConcurrencyToken().HasMaxLength(36);
        entity.HasIndex(e => e.Slug).IsUnique();
        entity.HasIndex(e => e.Status);
    }
    private static void ConfigureChainTxOutbox(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<ChainTxOutbox>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.FunctionName).IsRequired().HasMaxLength(255);
        entity.Property(e => e.Target).IsRequired().HasMaxLength(255);
        entity.Property(e => e.Data).IsRequired();
        entity.Property(e => e.Fingerprint).IsRequired().HasMaxLength(64);
        entity.Property(e => e.TxHash).HasMaxLength(66);
        entity.Property(e => e.Status).HasConversion<string>().IsRequired().HasMaxLength(50);
        entity.Property(e => e.Error).HasMaxLength(2000);
        entity.HasIndex(e => e.Fingerprint).IsUnique();
        entity.HasIndex(e => e.Status);
        entity.HasIndex(e => e.SubmittedAt);
        entity.HasIndex(e => e.TxHash);
    }

    private static void ConfigureSupplierOnChain(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<SupplierOnChain>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.Wallet).IsRequired().HasMaxLength(66);
        entity.Property(e => e.IpfsMetadataCid).IsRequired().HasMaxLength(100);
        entity.Property(e => e.Jurisdiction).IsRequired().HasMaxLength(2);
        entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
        entity.Property(e => e.TxHash).HasMaxLength(66);
        entity.HasIndex(e => e.SupplierId).IsUnique();
        entity.HasIndex(e => e.Wallet);
        entity.HasIndex(e => e.IndexedAt);
    }

    private static void ConfigureProductOnChain(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<ProductOnChain>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.MetadataHashHex).IsRequired().HasMaxLength(64);
        entity.Property(e => e.IpfsCid).IsRequired().HasMaxLength(100);
        entity.Property(e => e.Jurisdiction).IsRequired().HasMaxLength(2);
        entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
        entity.Property(e => e.TxHash).HasMaxLength(66);
        entity.HasIndex(e => e.ProductId).IsUnique();
        entity.HasIndex(e => e.SupplierId);
        entity.HasIndex(e => e.IndexedAt);
    }

    private static void ConfigureCertificateOnChain(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<CertificateOnChain>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.CertId).IsRequired().HasMaxLength(100);
        entity.Property(e => e.ProductId).IsRequired().HasMaxLength(100);
        entity.Property(e => e.Certifier).IsRequired().HasMaxLength(255);
        entity.Property(e => e.DocumentCid).IsRequired().HasMaxLength(100);
        entity.Property(e => e.ScopeCid).IsRequired().HasMaxLength(100);
        entity.Property(e => e.Country).IsRequired().HasMaxLength(2);
        entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
        entity.Property(e => e.TxHash).HasMaxLength(66);
        entity.HasIndex(e => e.CertId).IsUnique();
        entity.HasIndex(e => e.ProductId);
        entity.HasIndex(e => e.IndexedAt);
    }

    private static void ConfigureTraceabilityEventOnChain(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<TraceabilityEventOnChain>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.EventType).IsRequired().HasMaxLength(100);
        entity.Property(e => e.Actor).IsRequired().HasMaxLength(255);
        entity.Property(e => e.LocationCid).IsRequired().HasMaxLength(100);
        entity.Property(e => e.EvidenceCid).IsRequired().HasMaxLength(100);
        entity.Property(e => e.NotesCid).IsRequired().HasMaxLength(100);
        entity.Property(e => e.TxHash).HasMaxLength(66);
        entity.HasIndex(e => e.ProductId);
        entity.HasIndex(e => e.BatchId);
        entity.HasIndex(e => e.TimestampUnix);
        entity.HasIndex(e => e.IndexedAt);
    }

    private static void ConfigureOutboxMessage(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<OutboxMessage>();
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.EventType).IsRequired().HasMaxLength(255);
        entity.Property(e => e.Payload).IsRequired();
        entity.Property(e => e.Error).HasMaxLength(2000);
        entity.HasIndex(e => e.ProcessedAt);
        entity.HasIndex(e => e.CreatedAtUtc);
        entity.HasIndex(e => new { e.ProcessedAt, e.CreatedAtUtc }).HasDatabaseName("IX_OutboxMessages_Pending");
    }
}
internal sealed class HalalProfileJsonConverter : ValueConverter<HalalProfile?, string?>
{
    public static readonly HalalProfileJsonConverter Instance = new();
    private static readonly System.Text.Json.JsonSerializerOptions Json = new() { PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase };
    public HalalProfileJsonConverter() : base(
        v => v == null ? null : System.Text.Json.JsonSerializer.Serialize(v, Json),
        s => string.IsNullOrWhiteSpace(s) ? null : System.Text.Json.JsonSerializer.Deserialize<HalalProfile>(s, Json)) { }
}
internal sealed class HalalProfileValueComparer : ValueComparer<HalalProfile?>
{
    public static readonly HalalProfileValueComparer Instance = new();
    public HalalProfileValueComparer() : base(
        (a, b) => System.Text.Json.JsonSerializer.Serialize(a, (System.Text.Json.JsonSerializerOptions?)null) == System.Text.Json.JsonSerializer.Serialize(b, (System.Text.Json.JsonSerializerOptions?)null),
        v => v == null ? 0 : System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null).GetHashCode(),
        v => v == null ? null : System.Text.Json.JsonSerializer.Deserialize<HalalProfile>(System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null), (System.Text.Json.JsonSerializerOptions?)null)) { }
}

internal sealed class WholesaleTiersJsonConverter : ValueConverter<List<WholesalePriceTier>, string>
{
    public static readonly WholesaleTiersJsonConverter Instance = new();
    private static readonly System.Text.Json.JsonSerializerOptions Json = new() { PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase };
    public WholesaleTiersJsonConverter() : base(
        v => System.Text.Json.JsonSerializer.Serialize(v ?? new List<WholesalePriceTier>(), Json),
        s => string.IsNullOrWhiteSpace(s) ? new List<WholesalePriceTier>() : System.Text.Json.JsonSerializer.Deserialize<List<WholesalePriceTier>>(s, Json) ?? new List<WholesalePriceTier>()) { }
}
internal sealed class WholesaleTiersValueComparer : ValueComparer<List<WholesalePriceTier>>
{
    public static readonly WholesaleTiersValueComparer Instance = new();
    public WholesaleTiersValueComparer() : base(
        (a, b) => (a ?? new()).SequenceEqual(b ?? new()),
        a => (a ?? new()).Aggregate(0, (h, t) => HashCode.Combine(h, t.MinQuantity, t.UnitPrice, t.Currency)),
        a => (a ?? new()).ToList()) { }
}

internal sealed class GuidListJsonConverter : ValueConverter<List<Guid>, string>
{
    public static readonly GuidListJsonConverter Instance = new();
    public GuidListJsonConverter() : base(
        v => System.Text.Json.JsonSerializer.Serialize(v ?? new List<Guid>(), (System.Text.Json.JsonSerializerOptions?)null),
        s => string.IsNullOrWhiteSpace(s) ? new List<Guid>() : System.Text.Json.JsonSerializer.Deserialize<List<Guid>>(s, (System.Text.Json.JsonSerializerOptions?)null) ?? new List<Guid>()) { }
}
internal sealed class GuidListValueComparer : ValueComparer<List<Guid>>
{
    public static readonly GuidListValueComparer Instance = new();
    public GuidListValueComparer() : base(
        (a,b) => (a ?? new()).SequenceEqual(b ?? new()),
        a => (a ?? new()).Aggregate(0, (h, v) => HashCode.Combine(h, v)),
        a => (a ?? new()).ToList()) { }
}

internal sealed class StringListJsonConverter : ValueConverter<List<string>, string>
{
    public static readonly StringListJsonConverter Instance = new();
    public StringListJsonConverter() : base(
        v => System.Text.Json.JsonSerializer.Serialize(v ?? new List<string>(), (System.Text.Json.JsonSerializerOptions?)null),
        s => string.IsNullOrWhiteSpace(s) ? new List<string>() : System.Text.Json.JsonSerializer.Deserialize<List<string>>(s, (System.Text.Json.JsonSerializerOptions?)null) ?? new List<string>()) { }
}
internal sealed class StringListValueComparer : ValueComparer<List<string>>
{
    public static readonly StringListValueComparer Instance = new();
    public StringListValueComparer() : base(
        (a,b) => (a ?? new()).SequenceEqual(b ?? new(), StringComparer.Ordinal),
        a => (a ?? new()).Aggregate(0, (h, v) => HashCode.Combine(h, v)),
        a => (a ?? new()).ToList()) { }
}

internal sealed class StringListNullableJsonConverter : ValueConverter<List<string>?, string?>
{
    public static readonly StringListNullableJsonConverter Instance = new();
    public StringListNullableJsonConverter() : base(
        v => v == null ? null : System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null),
        s => string.IsNullOrWhiteSpace(s) ? null : System.Text.Json.JsonSerializer.Deserialize<List<string>>(s, (System.Text.Json.JsonSerializerOptions?)null) ?? new List<string>()) { }
}
internal sealed class StringListNullableValueComparer : ValueComparer<List<string>?>
{
    public static readonly StringListNullableValueComparer Instance = new();
    public StringListNullableValueComparer() : base(
        (a,b) => (a ?? new()).SequenceEqual(b ?? new(), StringComparer.Ordinal),
        a => (a ?? new()).Aggregate(0, (h, v) => HashCode.Combine(h, v)),
        a => a == null ? null : a.ToList()) { }
}

internal sealed class StringArrayJsonConverter : ValueConverter<string[], string>
{
    public static readonly StringArrayJsonConverter Instance = new();
    public StringArrayJsonConverter() : base(
        v => System.Text.Json.JsonSerializer.Serialize(v ?? Array.Empty<string>(), (System.Text.Json.JsonSerializerOptions?)null),
        s => string.IsNullOrWhiteSpace(s) ? Array.Empty<string>() : System.Text.Json.JsonSerializer.Deserialize<string[]>(s, (System.Text.Json.JsonSerializerOptions?)null) ?? Array.Empty<string>()) { }
}
internal sealed class StringArrayValueComparer : ValueComparer<string[]>
{
    public static readonly StringArrayValueComparer Instance = new();
    public StringArrayValueComparer() : base(
        (a,b) => (a ?? Array.Empty<string>()).SequenceEqual(b ?? Array.Empty<string>(), StringComparer.Ordinal),
        a => (a ?? Array.Empty<string>()).Aggregate(0, (h, v) => HashCode.Combine(h, v)),
        a => (a ?? Array.Empty<string>()).ToArray()) { }
}

internal sealed class FloatArrayJsonConverter : ValueConverter<float[], string>
{
    public static readonly FloatArrayJsonConverter Instance = new();
    public FloatArrayJsonConverter() : base(
        v => System.Text.Json.JsonSerializer.Serialize(v ?? Array.Empty<float>(), (System.Text.Json.JsonSerializerOptions?)null),
        s => string.IsNullOrWhiteSpace(s) ? Array.Empty<float>() : System.Text.Json.JsonSerializer.Deserialize<float[]>(s, (System.Text.Json.JsonSerializerOptions?)null) ?? Array.Empty<float>()) { }
}
internal sealed class FloatArrayValueComparer : ValueComparer<float[]>
{
    public static readonly FloatArrayValueComparer Instance = new();
    public FloatArrayValueComparer() : base(
        (a,b) => (a ?? Array.Empty<float>()).SequenceEqual(b ?? Array.Empty<float>()),
        a => (a ?? Array.Empty<float>()).Aggregate(0, (h, v) => HashCode.Combine(h, v)),
        a => (a ?? Array.Empty<float>()).ToArray()) { }
}
