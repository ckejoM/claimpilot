namespace ClaimPilot.CoreApi.Domain;

public class Policy
{
    public Guid Id { get; set; }
    public string PolicyNumber { get; set; } = null!;
    public string HolderName { get; set; } = null!;
    public string PlanCode { get; set; } = null!;
    public decimal CoverageLimit { get; set; }
    public decimal Deductible { get; set; }
    public DateOnly ValidFrom { get; set; }
    public DateOnly ValidTo { get; set; }
    public bool IsActive { get; set; }
    public bool IsValidOn(DateOnly date)
    {
        return IsActive && date >= ValidFrom && date <= ValidTo;
    }
}