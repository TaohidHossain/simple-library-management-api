using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using AuditLog = LibraryManagementApi.Models.AuditLog;

namespace LibraryManagementApi.Interceptors;


public class AuditInterceptor: SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;
        if (context is null)
            return base.SavingChangesAsync(eventData, result, cancellationToken);

        var AuditLogs = new List<AuditLog>();

        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added ||
                entry.State == EntityState.Modified ||
                entry.State == EntityState.Deleted)
            {
                var auditLog = new AuditLog
                {
                    EntityName = entry.Entity.GetType().Name,
                    Action = entry.State.ToString(),
                    OccuredAt = DateTime.UtcNow
                };
                AuditLogs.Add(auditLog);
            }
        }

        if (AuditLogs.Count > 0)
        {
            context.Set<AuditLog>().AddRange(AuditLogs);
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

}