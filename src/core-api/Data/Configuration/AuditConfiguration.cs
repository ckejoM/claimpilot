using ClaimPilot.CoreApi.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClaimPilot.CoreApi.Data.Configuration;

public class AuditConfiguration : IEntityTypeConfiguration<AuditEntry>
{
    public void Configure(EntityTypeBuilder<AuditEntry> builder)
    {
        builder.HasOne<Claim>()
            .WithMany()
            .HasForeignKey(a => a.ClaimId);
    }
}