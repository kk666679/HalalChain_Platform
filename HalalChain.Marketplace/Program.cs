using HalalChain.Marketplace.Realtime;
using HalalChain.Marketplace.Services;
using Microsoft.AspNetCore.Components.Authorization;
using HalalChain.Marketplace.Services.Wishlist;
using HalalChain.Marketplace.State;
using HalalChain.Marketplace.State.Cart;
using HalalChain.Marketplace.Services.Abstractions;
using HalalChain.Marketplace.State.Abstractions;
using HalalChain.Marketplace.Data;
using HalalChain.Marketplace.DependencyInjection;
using HalalChain.Marketplace.Repositories;
using HalalChain.Marketplace.Models.Mapping;
using HalalChain.Platform.Contracts.Auth;
using HalalChain.Platform.Http.Abstractions;
using HalalChain.Platform.Http.Extensions;
using HalalChain.Application.Tenancy;
using HalalChain.Marketplace.Services.Tenancy;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Radzen;
using System.Globalization;
using AutoMapper;

namespace HalalChain.Marketplace;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddRazorPages();
        builder.Services.AddServerSideBlazor();
        builder.Services.AddAuthorization();
        builder.Services.AddScoped<AuthenticationStateProvider, PlatformAuthenticationStateProvider>();
        builder.Services.AddCascadingAuthenticationState();
        builder.Services.AddSignalR();
        builder.Services.AddHealthChecks();
        builder.Services.AddHttpContextAccessor();

        builder.Services.AddRadzenComponents();

        // ── Platform Database (PostgreSQL if configured, otherwise SQLite fallback) ─
        builder.Services.AddDbContext<PlatformDbContext>(o =>
        {
            var platformConn = builder.Configuration.GetConnectionString("PlatformConnection")
                ?? builder.Configuration.GetConnectionString("DefaultConnection");

            if (!string.IsNullOrWhiteSpace(platformConn) &&
                (platformConn.Contains("Host=", StringComparison.OrdinalIgnoreCase) ||
                 platformConn.Contains("host=", StringComparison.OrdinalIgnoreCase) ||
                 platformConn.Contains("Port=", StringComparison.OrdinalIgnoreCase)))
            {
                o.UseNpgsql(platformConn, opts => opts.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery));
                return;
            }

            var sqlitePath = builder.Configuration.GetConnectionString("PlatformSqlite")
                ?? $"Data Source={builder.Environment.ContentRootPath}/platform-marketplace.db";
            o.UseSqlite(sqlitePath);
            Console.WriteLine($"[startup] Platform DB using SQLite fallback at: {sqlitePath}");
        });

        // ── Dashboard Services (config, caching, navigation) ──────────────────
        builder.Services.AddDbContext<ApplicationDbContext>(o =>
        {
            var conn = builder.Configuration.GetConnectionString("DashboardConnection")
                ?? $"Data Source={builder.Environment.ContentRootPath}/marketplace.db";
            o.UseSqlite(conn);
        });

        // ── AutoMapper for domain → ViewModel mapping ──────────────────────
        // Scanning by assembly marker type picks up MappingProfile and any other
// profile defined in this assembly.
builder.Services.AddAutoMapper(cfg => cfg.AddMaps(typeof(MappingProfile).Assembly));

        // ── Repository Registrations (all catalog, commerce, halal, etc.) ──
        builder.Services.AddScoped<IProductRepository, ProductRepository>();
        builder.Services.AddScoped<IBrandRepository, BrandRepository>();
        builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        builder.Services.AddScoped<ITaxonomyCategoryRepository, TaxonomyCategoryRepository>();
        builder.Services.AddScoped<ISubcategoryRepository, SubcategoryRepository>();
        builder.Services.AddScoped<IProductTypeRepository, ProductTypeRepository>();
        builder.Services.AddScoped<IProductAttributeRepository, ProductAttributeRepository>();
        builder.Services.AddScoped<ICertificationBodyRepository, CertificationBodyRepository>();
        builder.Services.AddScoped<IFacilityRepository, FacilityRepository>();
        builder.Services.AddScoped<ICountryRepository, CountryRepository>();

        builder.Services.AddScoped<IVendorRepository, VendorRepository>();
        builder.Services.AddScoped<ICertificateRepository, CertificateRepository>();
        builder.Services.AddScoped<IHalalVerificationRepository, HalalVerificationRepository>();
        builder.Services.AddScoped<IOrderRepository, OrderRepository>();
        builder.Services.AddScoped<IVendorOrderRepository, VendorOrderRepository>();
        builder.Services.AddScoped<ICartRepository, CartRepository>();
        builder.Services.AddScoped<IWishlistRepository, WishlistRepository>();

        builder.Services.AddDashboardServices(builder.Configuration);
        builder.Services.AddDashboardBackgroundJobs();

        // Shared API client with resilience & correlation ID
        builder.Services.AddHalalChainApiClient(builder.Configuration);

        // Shared Platform API transport (typed HttpClient + PlatformApiSender).
        // AddHalalChainApiClient registers IApiClient, not IPlatformApiClient, so
        // without these two lines CartState and the routed cart/wishlist services
        // have no IPlatformApiClient to resolve and host validation fails at startup.
        // IPlatformTokenAccessor is registered as AuthService further down.
        builder.Services.AddPlatformHttpClient(client =>
        {
            var platformApiBaseUrl = builder.Configuration["PlatformApi:BaseUrl"]
                ?? builder.Configuration["Api:BaseUrl"]
                ?? throw new InvalidOperationException("PlatformApi:BaseUrl or Api:BaseUrl is required.");
            client.BaseAddress = new Uri(platformApiBaseUrl);
        });
        builder.Services.AddPlatformApiClient();

        builder.Services.AddScoped<IApiNotifier, MarketplaceApiNotifier>();
        builder.Services.AddScoped<ICurrentUserAccessor, HttpContextUserAccessor>();

        // Tenant isolation (P6): every dashboard/config read is scoped to the ambient tenant.
        builder.Services.AddScoped<ITenantContext, HttpContextTenantContext>();

        // AuthService owns the JWT state and also implements IPlatformTokenAccessor so the
        // shared typed HttpClient can attach the bearer header. Registering it once as the
        // accessor (and again as AuthService) lets Blazor components @inject AuthService while
        // the sender resolves the same scoped instance — this avoids the circular dependency
        // that a separate wrapper accessor would create.
        builder.Services.AddScoped<AuthService>();
        builder.Services.AddScoped<IPlatformTokenAccessor, AuthService>();

        var jwtSection = builder.Configuration.GetSection("Jwt");
        if (!string.IsNullOrEmpty(jwtSection["Key"]))
        {
            builder.Services.Configure<JwtSettings>(jwtSection);
        }

        builder.Services.AddScoped<AppState>();
        builder.Services.AddScoped<NotificationState>();
        builder.Services.AddScoped<CartState>();

        // Routed services: InMemory + Api + Router (flag-controlled)
        builder.Services.AddRoutedService<IWishlistService, WishlistServiceInMemory, WishlistServiceApi, WishlistServiceRouter>();
        builder.Services.AddRoutedService<ICartState, CartStateInMemory, CartStateApi, CartStateRouter>();

        // Unchanged: already API-backed or client-side
        builder.Services.AddScoped<INotificationService, Marketplace.Services.NotificationService>();
        builder.Services.AddScoped<IThemeService, Marketplace.Services.ThemeService>();
        builder.Services.AddScoped<ISearchService, SearchService>();

        // ── Real-time SignalR notification services ──────────────────────────
        builder.Services.AddScoped<ICartNotificationService, CartNotificationService>();
        builder.Services.AddScoped<IOrderNotificationService, OrderNotificationService>();

        var supportedCultures = new[] { "en", "ms", "id", "th", "vi", "tl", "zh-Hans", "ar" }
            .Select(c => new CultureInfo(c))
            .ToList();
        builder.Services.Configure<RequestLocalizationOptions>(opts =>
        {
            opts.DefaultRequestCulture = new RequestCulture("en");
            opts.SupportedCultures = supportedCultures;
            opts.SupportedUICultures = supportedCultures;
            opts.RequestCultureProviders.Insert(0, new CookieRequestCultureProvider { CookieName = "hc-culture" });
            opts.RequestCultureProviders.Insert(1, new QueryStringRequestCultureProvider { QueryStringKey = "culture" });
        });

        var app = builder.Build();

        // ── Apply pending EF Core migrations / ensure schema ─────────────────
        using (var scope = app.Services.CreateScope())
        {
            static async Task<bool> HasUserTablesAsync(DbContext db)
            {
                var connection = db.Database.GetDbConnection();
                var shouldClose = connection.State != System.Data.ConnectionState.Open;
                if (shouldClose) await connection.OpenAsync();
                try
                {
                    using var command = connection.CreateCommand();
                    command.CommandText = db.Database.IsSqlite()
                        ? "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%' AND name NOT LIKE '__EF%';"
                        : "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = 'public' AND table_type = 'BASE TABLE' AND table_name <> '__EFMigrationsHistory';";
                    var count = Convert.ToInt32(await command.ExecuteScalarAsync());
                    return count > 0;
                }
                finally
                {
                    if (shouldClose) await connection.CloseAsync();
                }
            }

            static async Task EnsureSqliteSchemaAsync(DbContext db, bool useMigrations)
            {
                if (!db.Database.IsRelational()) return;

                var migrations = db.Database.GetMigrations().ToList();
                if (useMigrations && migrations.Count > 0)
                {
                    var applied = (await db.Database.GetAppliedMigrationsAsync()).ToList();
                    if (applied.Count == 0 && await HasUserTablesAsync(db))
                    {
                        // Pre-migration local dev DB: rebuild to a known-good schema.
                        await db.Database.EnsureDeletedAsync();
                    }

                    await db.Database.MigrateAsync();
                    return;
                }

                var created = await db.Database.EnsureCreatedAsync();
                if (created) return;

                if (!await HasUserTablesAsync(db))
                {
                    await db.Database.EnsureDeletedAsync();
                    await db.Database.EnsureCreatedAsync();
                }
            }

            static async Task EnsurePostgresSchemaAsync(DbContext db)
            {
                if (!db.Database.IsRelational()) return;

                var migrations = db.Database.GetMigrations().ToList();
                if (migrations.Count > 0)
                {
                    var pending = (await db.Database.GetPendingMigrationsAsync()).ToList();
                    if (pending.Count == 0) return;

                    var applied = (await db.Database.GetAppliedMigrationsAsync()).ToList();
                    if (applied.Count == 0 && await HasUserTablesAsync(db))
                    {
                        throw new InvalidOperationException(
                            $"Database '{db.GetType().Name}' has existing tables but no EF migration history. " +
                            "Baseline the initial migration or recreate the database before startup.");
                    }

                    await db.Database.MigrateAsync();
                    return;
                }

                // No migrations: create schema idempotently for fresh dev DBs.
                await db.Database.EnsureCreatedAsync();
            }

            var dashboardDb = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await EnsureSqliteSchemaAsync(dashboardDb, useMigrations: true);

            var platformDb = scope.ServiceProvider.GetRequiredService<PlatformDbContext>();
            if (platformDb.Database.IsNpgsql())
            {
                await EnsurePostgresSchemaAsync(platformDb);
            }
            else
            {
                // Platform migrations are generated for PostgreSQL; SQLite dev fallback uses EnsureCreated.
                await EnsureSqliteSchemaAsync(platformDb, useMigrations: false);
            }
        }

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
            app.UseHttpsRedirection();
        }
        app.UseStaticFiles();
        app.UseRequestLocalization();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapRazorPages();
        app.MapBlazorHub();
        app.MapHub<NotificationHub>("/hubs/notifications");
        app.MapHub<CartHub>("/hubs/cart");
        app.MapHub<OrderHub>("/hubs/orders");

        // ── Dashboard API endpoints ──────────────────────────────────────────
        app.MapDashboardEndpoints();

        app.MapFallbackToPage("/_Host");
        app.MapHealthChecks("/health");
        app.MapHealthChecks("/health/live");
        app.MapHealthChecks("/health/ready");
        await app.RunAsync();
    }
}

