using ClaimPilot.CoreApi.Domain;
using Microsoft.EntityFrameworkCore;

namespace ClaimPilot.CoreApi.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ClaimPilotDbContext context)
    {
        if (await context.Policies.AnyAsync())
            return;

        context.Policies.AddRange(
            new Policy
            {
                Id = Guid.NewGuid(),
                PolicyNumber = "POL-2026-001",
                HolderName = "Marko Petrović",
                PlanCode = "HOME-GOLD-2026",
                CoverageLimit = 50000m,
                Deductible = 200m,
                ValidFrom = new DateOnly(2026, 1, 1),
                ValidTo = new DateOnly(2026, 12, 31),
                IsActive = true
            },
            new Policy
            {
                Id = Guid.NewGuid(),
                PolicyNumber = "POL-2026-002",
                HolderName = "Ana Jovanović",
                PlanCode = "AUTO-BASIC-2026",
                CoverageLimit = 15000m,
                Deductible = 300m,
                ValidFrom = new DateOnly(2026, 1, 1),
                ValidTo = new DateOnly(2026, 12, 31),
                IsActive = true
            },
            new Policy
            {
                Id = Guid.NewGuid(),
                PolicyNumber = "POL-2025-999",
                HolderName = "Nikola Ilić",
                PlanCode = "HOME-GOLD-2026",
                CoverageLimit = 50000m,
                Deductible = 200m,
                ValidFrom = new DateOnly(2025, 1, 1),
                ValidTo = new DateOnly(2025, 12, 31),
                IsActive = false
            }
        );

        await context.SaveChangesAsync();
    }
}