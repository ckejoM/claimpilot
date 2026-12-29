using ClaimPilot.CoreApi.Domain;
using Microsoft.EntityFrameworkCore;

namespace ClaimPilot.CoreApi.Data;

public class ClaimPilotDbContext(DbContextOptions<ClaimPilotDbContext> options) : DbContext(options)
{
    public DbSet<Claim> Claims => Set<Claim>();
    public DbSet<Policy> Policies => Set<Policy>();
    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();
    public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ClaimPilotDbContext).Assembly);
    }
}
