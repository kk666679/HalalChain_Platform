using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HalalChain.Platform.Api.Persistence.Interceptors;

/// <summary>
/// Automatically stamps CreatedAt/UpdatedAt and rotates the ConcurrencyStamp
/// on every SaveChanges, keeping audit fields consistent without per-entity
/// boilerplate. Idempotent: only overwrites when the value is the default.
/// </summary>
public sealed class AuditingSaveChangesInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Stamp(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Stamp(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void Stamp(DbContext? context)
    {
        if (context is null) return;
        var now = DateTimeOffset.UtcNow;
        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added)
            {
                SetIfDefault(entry.Entity, "CreatedAt", now);
                SetIfDefault(entry.Entity, "UpdatedAt", now);
                EnsureStamp(entry.Entity);
            }
            else if (entry.State == EntityState.Modified)
            {
                SetProperty(entry.Entity, "UpdatedAt", now);
                RotateStamp(entry.Entity);
            }
        }
    }

    private static void SetIfDefault(object entity, string propertyName, DateTimeOffset value)
    {
        var prop = entity.GetType().GetProperty(propertyName);
        if (prop is null || !prop.CanWrite) return;
        var current = prop.GetValue(entity);
        if (current is DateTimeOffset dto && dto == default)
            prop.SetValue(entity, value);
        else if (current is null)
            prop.SetValue(entity, value);
    }

    private static void SetProperty(object entity, string propertyName, DateTimeOffset value)
    {
        var prop = entity.GetType().GetProperty(propertyName);
        if (prop is not null && prop.CanWrite)
            prop.SetValue(entity, value);
    }

    private static void EnsureStamp(object entity)
    {
        var prop = entity.GetType().GetProperty("ConcurrencyStamp");
        if (prop is null || !prop.CanWrite) return;
        if (prop.GetValue(entity) is string s && !string.IsNullOrWhiteSpace(s)) return;
        prop.SetValue(entity, Guid.NewGuid().ToString("N"));
    }

    private static void RotateStamp(object entity)
    {
        var prop = entity.GetType().GetProperty("ConcurrencyStamp");
        if (prop is not null && prop.CanWrite)
            prop.SetValue(entity, Guid.NewGuid().ToString("N"));
    }
}
