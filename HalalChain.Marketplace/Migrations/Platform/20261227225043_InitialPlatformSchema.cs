using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HalalChain.Marketplace.Migrations.Platform;

/// <inheritdoc />
public partial class _20261227225043_InitialPlatformSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Brands",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Slug = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                LogoUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                CountryOfOrigin = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                WebsiteUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Brands", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Slug = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                ParentId = table.Column<Guid>(type: "uuid", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categories", x => x.Id);
                table.ForeignKey(
                    name: "FK_Categories_Categories_ParentId",
                    column: x => x.ParentId,
                    principalTable: "Categories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CertificatesOnChain",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CertId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                ProductId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Certifier = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                DocumentCid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                IssuedAtUnix = table.Column<long>(type: "bigint", nullable: false),
                ExpiresAtUnix = table.Column<long>(type: "bigint", nullable: false),
                ScopeCid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Country = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                Status = table.Column<int>(type: "integer", maxLength: 50, nullable: false),
                TxHash = table.Column<string>(type: "character varying(66)", maxLength: 66, nullable: false),
                BlockNumber = table.Column<int>(type: "integer", nullable: false),
                IndexedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CertificatesOnChain", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CertificationBodies",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Slug = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Country = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                Acronym = table.Column<string>(type: "text", nullable: true),
                WebsiteUrl = table.Column<string>(type: "text", nullable: true),
                LogoUrl = table.Column<string>(type: "text", nullable: true),
                TrustTier = table.Column<int>(type: "integer", nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CertificationBodies", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ChainTxOutboxes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                FunctionName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Target = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Data = table.Column<string>(type: "text", nullable: false),
                Fingerprint = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                TxHash = table.Column<string>(type: "character varying(66)", maxLength: 66, nullable: false),
                Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                BlockNumber = table.Column<int>(type: "integer", nullable: true),
                SubmittedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Error = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ChainTxOutboxes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Countries",
            columns: table => new
            {
                Iso2 = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                Iso3 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Region = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Countries", x => x.Iso2);
            });

        migrationBuilder.CreateTable(
            name: "Departments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Slug = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                IconClass = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                HeroImageUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                SortOrder = table.Column<int>(type: "integer", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Departments", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Facilities",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                VendorId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                City = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Country = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                Latitude = table.Column<double>(type: "double precision", nullable: true),
                Longitude = table.Column<double>(type: "double precision", nullable: true),
                CertificationBodyIds = table.Column<string>(type: "text", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Facilities", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Orders",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CustomerId = table.Column<Guid>(type: "uuid", nullable: false),
                Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, defaultValue: "MYR"),
                ShippingAddress = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                PaymentToken = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Orders", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "OutboxMessages",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                EventType = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Payload = table.Column<string>(type: "text", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ProcessedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                Error = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                RetryCount = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OutboxMessages", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ProductAttributes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                IsFilterable = table.Column<bool>(type: "boolean", nullable: false),
                IsVariantAttribute = table.Column<bool>(type: "boolean", nullable: false),
                SortOrder = table.Column<int>(type: "integer", nullable: false),
                OptionValues = table.Column<string>(type: "text", nullable: false),
                MinValue = table.Column<decimal>(type: "numeric", nullable: true),
                MaxValue = table.Column<decimal>(type: "numeric", nullable: true),
                Unit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductAttributes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ProductEmbeddings",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                Embedding = table.Column<float[]>(type: "real[]", nullable: false),
                Dimension = table.Column<int>(type: "integer", nullable: false),
                Model = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductEmbeddings", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ProductsOnChain",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ProductId = table.Column<string>(type: "text", nullable: false),
                SupplierId = table.Column<string>(type: "text", nullable: false),
                MetadataHashHex = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                IpfsCid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Jurisdiction = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                CurrentCertId = table.Column<string>(type: "text", nullable: false),
                RegisteredAtUnix = table.Column<long>(type: "bigint", nullable: false),
                UpdatedAtUnix = table.Column<long>(type: "bigint", nullable: false),
                Status = table.Column<int>(type: "integer", maxLength: 50, nullable: false),
                TxHash = table.Column<string>(type: "character varying(66)", maxLength: 66, nullable: false),
                BlockNumber = table.Column<int>(type: "integer", nullable: false),
                IndexedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductsOnChain", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SuppliersOnChain",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SupplierId = table.Column<string>(type: "text", nullable: false),
                Wallet = table.Column<string>(type: "character varying(66)", maxLength: 66, nullable: false),
                IpfsMetadataCid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Jurisdiction = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                RegisteredAtUnix = table.Column<long>(type: "bigint", nullable: false),
                UpdatedAtUnix = table.Column<long>(type: "bigint", nullable: false),
                Status = table.Column<int>(type: "integer", maxLength: 50, nullable: false),
                TxHash = table.Column<string>(type: "character varying(66)", maxLength: 66, nullable: false),
                BlockNumber = table.Column<int>(type: "integer", nullable: false),
                IndexedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SuppliersOnChain", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "TraceabilityEventsOnChain",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                EventId = table.Column<string>(type: "text", nullable: false),
                ProductId = table.Column<string>(type: "text", nullable: false),
                BatchId = table.Column<string>(type: "text", nullable: false),
                Actor = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                EventType = table.Column<int>(type: "integer", maxLength: 100, nullable: false),
                LocationCid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                EvidenceCid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                NotesCid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                TimestampUnix = table.Column<long>(type: "bigint", nullable: false),
                TxHash = table.Column<string>(type: "character varying(66)", maxLength: 66, nullable: false),
                BlockNumber = table.Column<int>(type: "integer", nullable: false),
                LogIndex = table.Column<int>(type: "integer", nullable: false),
                IndexedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TraceabilityEventsOnChain", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Vendors",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Slug = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Country = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Vendors", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "TaxonomyCategories",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                DepartmentId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Slug = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                IconClass = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                SortOrder = table.Column<int>(type: "integer", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TaxonomyCategories", x => x.Id);
                table.ForeignKey(
                    name: "FK_TaxonomyCategories_Departments_DepartmentId",
                    column: x => x.DepartmentId,
                    principalTable: "Departments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "VendorOrders",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                VendorId = table.Column<Guid>(type: "uuid", nullable: false),
                Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Subtotal = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, defaultValue: "MYR"),
                TrackingNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VendorOrders", x => x.Id);
                table.ForeignKey(
                    name: "FK_VendorOrders_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_VendorOrders_Vendors_VendorId",
                    column: x => x.VendorId,
                    principalTable: "Vendors",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "TaxonomySubcategories",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Slug = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                SortOrder = table.Column<int>(type: "integer", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TaxonomySubcategories", x => x.Id);
                table.ForeignKey(
                    name: "FK_TaxonomySubcategories_TaxonomyCategories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "TaxonomyCategories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TaxonomyProductTypes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SubcategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Slug = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                SortOrder = table.Column<int>(type: "integer", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                PathSlug = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TaxonomyProductTypes", x => x.Id);
                table.ForeignKey(
                    name: "FK_TaxonomyProductTypes_TaxonomySubcategories_SubcategoryId",
                    column: x => x.SubcategoryId,
                    principalTable: "TaxonomySubcategories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                Slug = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                ShortDescription = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                Keywords = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                Status = table.Column<int>(type: "integer", nullable: false),
                ProductTypeId = table.Column<Guid>(type: "uuid", nullable: true),
                CategoryId = table.Column<Guid>(type: "uuid", nullable: true),
                CategoryId1 = table.Column<Guid>(type: "uuid", nullable: true),
                SecondaryCategories = table.Column<string>(type: "jsonb", nullable: false),
                VendorId = table.Column<Guid>(type: "uuid", nullable: false),
                BrandId = table.Column<Guid>(type: "uuid", nullable: true),
                Origin = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                CompareAtPrice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, defaultValue: "MYR"),
                Inventory = table.Column<int>(type: "integer", nullable: false),
                AverageRating = table.Column<decimal>(type: "numeric", nullable: false),
                ReviewCount = table.Column<int>(type: "integer", nullable: false),
                HalalProfile = table.Column<string>(type: "jsonb", nullable: true),
                Tags = table.Column<string>(type: "jsonb", nullable: false),
                Ingredients = table.Column<string>(type: "jsonb", nullable: false),
                AllergenWarnings = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                IsSearchIndexed = table.Column<bool>(type: "boolean", nullable: false),
                IsOutOfStock = table.Column<bool>(type: "boolean", nullable: false),
                RecommendationReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.Id);
                table.ForeignKey(
                    name: "FK_Products_Brands_BrandId",
                    column: x => x.BrandId,
                    principalTable: "Brands",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Products_Categories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "Categories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Products_Categories_CategoryId1",
                    column: x => x.CategoryId1,
                    principalTable: "Categories",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Products_TaxonomyProductTypes_ProductTypeId",
                    column: x => x.ProductTypeId,
                    principalTable: "TaxonomyProductTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Products_Vendors_VendorId",
                    column: x => x.VendorId,
                    principalTable: "Vendors",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CartItems",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CustomerId = table.Column<Guid>(type: "uuid", nullable: false),
                ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                Quantity = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CartItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_CartItems_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Certificates",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                CertificateNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                CertificationBody = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Jurisdiction = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false, defaultValue: "MY"),
                Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                IssueDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ExpiryDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Scope = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Certificates", x => x.Id);
                table.ForeignKey(
                    name: "FK_Certificates_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "DynamicPricingRules",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                VendorId = table.Column<Guid>(type: "uuid", nullable: false),
                ProductIds = table.Column<string>(type: "jsonb", nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                RuleType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Conditions = table.Column<string>(type: "jsonb", nullable: true),
                PriceAdjustment = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                AdjustmentType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                StartDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                EndDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                Priority = table.Column<int>(type: "integer", nullable: false),
                CustomerSegments = table.Column<string>(type: "jsonb", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ProductId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DynamicPricingRules", x => x.Id);
                table.ForeignKey(
                    name: "FK_DynamicPricingRules_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "OrderItems",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                VendorOrderId = table.Column<Guid>(type: "uuid", nullable: false),
                ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                Quantity = table.Column<int>(type: "integer", nullable: false),
                UnitPrice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, defaultValue: "MYR")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_OrderItems_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_OrderItems_VendorOrders_VendorOrderId",
                    column: x => x.VendorOrderId,
                    principalTable: "VendorOrders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ProductAttributeValues",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                AttributeId = table.Column<Guid>(type: "uuid", nullable: false),
                Value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductAttributeValues", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProductAttributeValues_ProductAttributes_AttributeId",
                    column: x => x.AttributeId,
                    principalTable: "ProductAttributes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ProductAttributeValues_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ProductMediaAssets",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                Url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                Type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                AltText = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                Caption = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                SortOrder = table.Column<int>(type: "integer", nullable: false),
                IsPrimary = table.Column<bool>(type: "boolean", nullable: false),
                BlurHash = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                VideoDurationSeconds = table.Column<int>(type: "integer", nullable: true),
                VideoThumbnailUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                VideoTranscript = table.Column<string>(type: "character varying(5000)", maxLength: 5000, nullable: true),
                Attribution = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductMediaAssets", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProductMediaAssets_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ProductSustainabilities",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                CarbonFootprintKgCo2 = table.Column<decimal>(type: "numeric", nullable: true),
                EcoRating = table.Column<int>(type: "integer", nullable: true),
                Certifications = table.Column<string>(type: "text", nullable: false),
                PackagingMaterial = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                RecyclablePercentage = table.Column<int>(type: "integer", nullable: true),
                ProductionEnergyKwh = table.Column<decimal>(type: "numeric", nullable: true),
                ProductionWaterLiters = table.Column<decimal>(type: "numeric", nullable: true),
                OriginCountry = table.Column<string>(type: "text", nullable: true),
                HasIso14001Certification = table.Column<bool>(type: "boolean", nullable: false),
                IsFairTrade = table.Column<bool>(type: "boolean", nullable: false),
                IsVegan = table.Column<bool>(type: "boolean", nullable: false),
                SustainabilityReportUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                LastUpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductSustainabilities", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProductSustainabilities_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ProductVariants",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                Sku = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Barcode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                Name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                VariantAttributes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, defaultValue: "MYR"),
                CompareAtPrice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                Stock = table.Column<int>(type: "integer", nullable: false),
                LowStockThreshold = table.Column<int>(type: "integer", nullable: false),
                NetQuantity = table.Column<decimal>(type: "numeric", nullable: true),
                NetUnit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                WholesaleTiers = table.Column<string>(type: "jsonb", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                SortOrder = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductVariants", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProductVariants_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "WishlistItems",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CustomerId = table.Column<Guid>(type: "uuid", nullable: false),
                ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WishlistItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_WishlistItems_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "HalalVerifications",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                ComplianceStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                PolicyVersion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "MY-v3"),
                Jurisdiction = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false, defaultValue: "MY"),
                ReasonCodes = table.Column<string>(type: "text", nullable: false),
                MissingEvidence = table.Column<string>(type: "text", nullable: false),
                RequiresHumanReview = table.Column<bool>(type: "boolean", nullable: false),
                VerifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                CertificateId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HalalVerifications", x => x.Id);
                table.ForeignKey(
                    name: "FK_HalalVerifications_Certificates_CertificateId",
                    column: x => x.CertificateId,
                    principalTable: "Certificates",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_HalalVerifications_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "VerificationAudits",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                VerificationId = table.Column<Guid>(type: "uuid", nullable: false),
                Action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Actor = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VerificationAudits", x => x.Id);
                table.ForeignKey(
                    name: "FK_VerificationAudits_HalalVerifications_VerificationId",
                    column: x => x.VerificationId,
                    principalTable: "HalalVerifications",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "VerificationEvidences",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                VerificationId = table.Column<Guid>(type: "uuid", nullable: false),
                EvidenceType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Source = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                Confidence = table.Column<double>(type: "double precision", nullable: false),
                CollectedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VerificationEvidences", x => x.Id);
                table.ForeignKey(
                    name: "FK_VerificationEvidences_HalalVerifications_VerificationId",
                    column: x => x.VerificationId,
                    principalTable: "HalalVerifications",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Brands_Slug",
            table: "Brands",
            column: "Slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CartItems_CustomerId",
            table: "CartItems",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_CartItems_CustomerId_ProductId",
            table: "CartItems",
            columns: new[] { "CustomerId", "ProductId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CartItems_ProductId",
            table: "CartItems",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_Categories_ParentId",
            table: "Categories",
            column: "ParentId");

        migrationBuilder.CreateIndex(
            name: "IX_Categories_Slug",
            table: "Categories",
            column: "Slug");

        migrationBuilder.CreateIndex(
            name: "IX_Certificates_CertificateNumber",
            table: "Certificates",
            column: "CertificateNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Certificates_ExpiryDate",
            table: "Certificates",
            column: "ExpiryDate");

        migrationBuilder.CreateIndex(
            name: "IX_Certificates_ProductId",
            table: "Certificates",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_Certificates_Status",
            table: "Certificates",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_CertificatesOnChain_CertId",
            table: "CertificatesOnChain",
            column: "CertId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CertificatesOnChain_IndexedAt",
            table: "CertificatesOnChain",
            column: "IndexedAt");

        migrationBuilder.CreateIndex(
            name: "IX_CertificatesOnChain_ProductId",
            table: "CertificatesOnChain",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_CertificationBodies_Country",
            table: "CertificationBodies",
            column: "Country");

        migrationBuilder.CreateIndex(
            name: "IX_CertificationBodies_Slug",
            table: "CertificationBodies",
            column: "Slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ChainTxOutboxes_Fingerprint",
            table: "ChainTxOutboxes",
            column: "Fingerprint",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ChainTxOutboxes_Status",
            table: "ChainTxOutboxes",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_ChainTxOutboxes_SubmittedAt",
            table: "ChainTxOutboxes",
            column: "SubmittedAt");

        migrationBuilder.CreateIndex(
            name: "IX_ChainTxOutboxes_TxHash",
            table: "ChainTxOutboxes",
            column: "TxHash");

        migrationBuilder.CreateIndex(
            name: "IX_Countries_Iso3",
            table: "Countries",
            column: "Iso3",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Countries_Name",
            table: "Countries",
            column: "Name");

        migrationBuilder.CreateIndex(
            name: "IX_Departments_Slug",
            table: "Departments",
            column: "Slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_DynamicPricingRules_IsActive",
            table: "DynamicPricingRules",
            column: "IsActive");

        migrationBuilder.CreateIndex(
            name: "IX_DynamicPricingRules_ProductId",
            table: "DynamicPricingRules",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_DynamicPricingRules_VendorId",
            table: "DynamicPricingRules",
            column: "VendorId");

        migrationBuilder.CreateIndex(
            name: "IX_Facilities_VendorId_Country",
            table: "Facilities",
            columns: new[] { "VendorId", "Country" });

        migrationBuilder.CreateIndex(
            name: "IX_HalalVerifications_CertificateId",
            table: "HalalVerifications",
            column: "CertificateId");

        migrationBuilder.CreateIndex(
            name: "IX_HalalVerifications_ComplianceStatus",
            table: "HalalVerifications",
            column: "ComplianceStatus");

        migrationBuilder.CreateIndex(
            name: "IX_HalalVerifications_ProductId",
            table: "HalalVerifications",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_HalalVerifications_VerifiedAt",
            table: "HalalVerifications",
            column: "VerifiedAt");

        migrationBuilder.CreateIndex(
            name: "IX_OrderItems_ProductId",
            table: "OrderItems",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderItems_VendorOrderId",
            table: "OrderItems",
            column: "VendorOrderId");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_CreatedAt",
            table: "Orders",
            column: "CreatedAt");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_CustomerId",
            table: "Orders",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_Status",
            table: "Orders",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_OutboxMessages_CreatedAtUtc",
            table: "OutboxMessages",
            column: "CreatedAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_OutboxMessages_Pending",
            table: "OutboxMessages",
            columns: new[] { "ProcessedAt", "CreatedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_OutboxMessages_ProcessedAt",
            table: "OutboxMessages",
            column: "ProcessedAt");

        migrationBuilder.CreateIndex(
            name: "IX_ProductAttributeValues_AttributeId",
            table: "ProductAttributeValues",
            column: "AttributeId");

        migrationBuilder.CreateIndex(
            name: "IX_ProductAttributeValues_ProductId",
            table: "ProductAttributeValues",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_ProductEmbeddings_ProductId",
            table: "ProductEmbeddings",
            column: "ProductId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ProductMediaAssets_ProductId",
            table: "ProductMediaAssets",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_Products_BrandId",
            table: "Products",
            column: "BrandId");

        migrationBuilder.CreateIndex(
            name: "IX_Products_CategoryId",
            table: "Products",
            column: "CategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Products_CategoryId1",
            table: "Products",
            column: "CategoryId1");

        migrationBuilder.CreateIndex(
            name: "IX_Products_HalalProfile_GIN",
            table: "Products",
            column: "HalalProfile")
            .Annotation("Npgsql:IndexMethod", "gin");

        migrationBuilder.CreateIndex(
            name: "IX_Products_IsSearchIndexed",
            table: "Products",
            column: "IsSearchIndexed");

        migrationBuilder.CreateIndex(
            name: "IX_Products_ProductTypeId",
            table: "Products",
            column: "ProductTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_Products_ProductTypeId_Price",
            table: "Products",
            columns: new[] { "ProductTypeId", "Price" });

        migrationBuilder.CreateIndex(
            name: "IX_Products_Slug",
            table: "Products",
            column: "Slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Products_UpdatedAt",
            table: "Products",
            column: "UpdatedAt");

        migrationBuilder.CreateIndex(
            name: "IX_Products_VendorId",
            table: "Products",
            column: "VendorId");

        migrationBuilder.CreateIndex(
            name: "IX_ProductsOnChain_IndexedAt",
            table: "ProductsOnChain",
            column: "IndexedAt");

        migrationBuilder.CreateIndex(
            name: "IX_ProductsOnChain_ProductId",
            table: "ProductsOnChain",
            column: "ProductId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ProductsOnChain_SupplierId",
            table: "ProductsOnChain",
            column: "SupplierId");

        migrationBuilder.CreateIndex(
            name: "IX_ProductSustainabilities_ProductId",
            table: "ProductSustainabilities",
            column: "ProductId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ProductVariants_Barcode",
            table: "ProductVariants",
            column: "Barcode");

        migrationBuilder.CreateIndex(
            name: "IX_ProductVariants_ProductId",
            table: "ProductVariants",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_ProductVariants_Sku",
            table: "ProductVariants",
            column: "Sku",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SuppliersOnChain_IndexedAt",
            table: "SuppliersOnChain",
            column: "IndexedAt");

        migrationBuilder.CreateIndex(
            name: "IX_SuppliersOnChain_SupplierId",
            table: "SuppliersOnChain",
            column: "SupplierId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SuppliersOnChain_Wallet",
            table: "SuppliersOnChain",
            column: "Wallet");

        migrationBuilder.CreateIndex(
            name: "IX_TaxonomyCategories_DepartmentId_Slug",
            table: "TaxonomyCategories",
            columns: new[] { "DepartmentId", "Slug" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TaxonomyProductTypes_PathSlug",
            table: "TaxonomyProductTypes",
            column: "PathSlug");

        migrationBuilder.CreateIndex(
            name: "IX_TaxonomyProductTypes_SubcategoryId_Slug",
            table: "TaxonomyProductTypes",
            columns: new[] { "SubcategoryId", "Slug" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TaxonomySubcategories_CategoryId_Slug",
            table: "TaxonomySubcategories",
            columns: new[] { "CategoryId", "Slug" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TraceabilityEventsOnChain_BatchId",
            table: "TraceabilityEventsOnChain",
            column: "BatchId");

        migrationBuilder.CreateIndex(
            name: "IX_TraceabilityEventsOnChain_IndexedAt",
            table: "TraceabilityEventsOnChain",
            column: "IndexedAt");

        migrationBuilder.CreateIndex(
            name: "IX_TraceabilityEventsOnChain_ProductId",
            table: "TraceabilityEventsOnChain",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_TraceabilityEventsOnChain_TimestampUnix",
            table: "TraceabilityEventsOnChain",
            column: "TimestampUnix");

        migrationBuilder.CreateIndex(
            name: "IX_VendorOrders_OrderId",
            table: "VendorOrders",
            column: "OrderId");

        migrationBuilder.CreateIndex(
            name: "IX_VendorOrders_Status",
            table: "VendorOrders",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_VendorOrders_VendorId",
            table: "VendorOrders",
            column: "VendorId");

        migrationBuilder.CreateIndex(
            name: "IX_Vendors_Slug",
            table: "Vendors",
            column: "Slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Vendors_Status",
            table: "Vendors",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_VerificationAudits_OccurredAt",
            table: "VerificationAudits",
            column: "OccurredAt");

        migrationBuilder.CreateIndex(
            name: "IX_VerificationAudits_VerificationId",
            table: "VerificationAudits",
            column: "VerificationId");

        migrationBuilder.CreateIndex(
            name: "IX_VerificationEvidences_VerificationId",
            table: "VerificationEvidences",
            column: "VerificationId");

        migrationBuilder.CreateIndex(
            name: "IX_WishlistItems_CustomerId",
            table: "WishlistItems",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_WishlistItems_CustomerId_ProductId",
            table: "WishlistItems",
            columns: new[] { "CustomerId", "ProductId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WishlistItems_ProductId",
            table: "WishlistItems",
            column: "ProductId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CartItems");

        migrationBuilder.DropTable(
            name: "CertificatesOnChain");

        migrationBuilder.DropTable(
            name: "CertificationBodies");

        migrationBuilder.DropTable(
            name: "ChainTxOutboxes");

        migrationBuilder.DropTable(
            name: "Countries");

        migrationBuilder.DropTable(
            name: "DynamicPricingRules");

        migrationBuilder.DropTable(
            name: "Facilities");

        migrationBuilder.DropTable(
            name: "OrderItems");

        migrationBuilder.DropTable(
            name: "OutboxMessages");

        migrationBuilder.DropTable(
            name: "ProductAttributeValues");

        migrationBuilder.DropTable(
            name: "ProductEmbeddings");

        migrationBuilder.DropTable(
            name: "ProductMediaAssets");

        migrationBuilder.DropTable(
            name: "ProductsOnChain");

        migrationBuilder.DropTable(
            name: "ProductSustainabilities");

        migrationBuilder.DropTable(
            name: "ProductVariants");

        migrationBuilder.DropTable(
            name: "SuppliersOnChain");

        migrationBuilder.DropTable(
            name: "TraceabilityEventsOnChain");

        migrationBuilder.DropTable(
            name: "VerificationAudits");

        migrationBuilder.DropTable(
            name: "VerificationEvidences");

        migrationBuilder.DropTable(
            name: "WishlistItems");

        migrationBuilder.DropTable(
            name: "VendorOrders");

        migrationBuilder.DropTable(
            name: "ProductAttributes");

        migrationBuilder.DropTable(
            name: "HalalVerifications");

        migrationBuilder.DropTable(
            name: "Orders");

        migrationBuilder.DropTable(
            name: "Certificates");

        migrationBuilder.DropTable(
            name: "Products");

        migrationBuilder.DropTable(
            name: "Brands");

        migrationBuilder.DropTable(
            name: "Categories");

        migrationBuilder.DropTable(
            name: "TaxonomyProductTypes");

        migrationBuilder.DropTable(
            name: "Vendors");

        migrationBuilder.DropTable(
            name: "TaxonomySubcategories");

        migrationBuilder.DropTable(
            name: "TaxonomyCategories");

        migrationBuilder.DropTable(
            name: "Departments");
    }
}
