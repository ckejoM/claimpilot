using ClaimPilot.CoreApi.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClaimPilot.CoreApi.Data.Configuration;

public class ClaimConfiguration : IEntityTypeConfiguration<Claim>
{
    public void Configure(EntityTypeBuilder<Claim> builder)
    {
        builder.Property(p => p.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(c => c.Status).HasConversion<string>();

        builder.HasOne<Policy>()
            .WithMany()
            .HasForeignKey(c => c.PolicyId);

        builder.Property(p => p.ClaimedAmount)
            .HasPrecision(18, 2);
    }
}