namespace ClaimPilot.CoreApi.Domain;

public class IdempotencyRecord 
{
    public required string Key { get; set; }
    public Guid ClaimId { get; set; }
    public DateTime CreatedAt { get; set; }
}