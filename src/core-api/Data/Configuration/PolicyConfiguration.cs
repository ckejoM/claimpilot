using ClaimPilot.CoreApi.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClaimPilot.CoreApi.Data.Configuration;

public class PolicyConfiguration : IEntityTypeConfiguration<Policy>
{
    public void Configure(EntityTypeBuilder<Policy> builder)
    {
        builder.HasIndex(p => p.PolicyNumber)
            .IsUnique();

        builder.Property(p => p.Deductible)
            .HasPrecision(18, 2);

        builder.Property(p => p.CoverageLimit)
            .HasPrecision(18, 2);
    }
}
