namespace ClaimPilot.CoreApi.Domain;

public class AuditEntry
{
    public Guid Id { get; set; }
    public Guid ClaimId { get; set; }
    public string Action { get; set; } = null!;
    public string Actor { get; set; } = null!;
    public string? DetailsJson { get; set; }
    public DateTime CreatedAt { get; set; }
}
