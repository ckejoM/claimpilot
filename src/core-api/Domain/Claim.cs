namespace ClaimPilot.CoreApi.Domain;

public class Claim
{
    public Guid Id { get; set; }
    public Guid PolicyId { get; set; }
    public required string Description { get; set; }
    public decimal ClaimedAmount { get; set; }
    public ClaimStatus Status { get; private set; } = ClaimStatus.Submitted;
    public string? AiRecommendation { get; set; }
    public decimal? SuggestedPayout { get; set; }
    public decimal? Confidence { get; set; }
    public string? CitationsJson { get; set; }
    public string? RiskFlagsJson { get; set; }
    public string? DecisionReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public void MarkAnalyzing()
    {
        if (Status != ClaimStatus.Submitted)
            throw new InvalidOperationException($"Cannot start analysis from status {Status}.");

        Status = ClaimStatus.Analyzing;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ApplyAiAnalysis(
        string recommendation,
        decimal suggestedPayout,
        decimal confidence,
        string? citationsJson,
        string? riskFlagsJson,
        bool requiresHumanApproval)
    {
        if (Status != ClaimStatus.Analyzing)
            throw new InvalidOperationException($"Cannot apply AI analysis from status {Status}.");

        AiRecommendation = recommendation;
        SuggestedPayout = suggestedPayout;
        Confidence = confidence;
        CitationsJson = citationsJson;
        RiskFlagsJson = riskFlagsJson;
        Status = requiresHumanApproval
            ? ClaimStatus.PendingApproval
            : (recommendation == "Approve" ? ClaimStatus.Approved : ClaimStatus.Rejected);
        UpdatedAt = DateTime.UtcNow;
    }

    public void Approve(string reason)
    {
        if (Status != ClaimStatus.PendingApproval)
            throw new InvalidOperationException($"Cannot approve claim in status {Status}.");

        Status = ClaimStatus.Approved;
        DecisionReason = reason;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reject(string reason)
    {
        if (Status != ClaimStatus.PendingApproval)
            throw new InvalidOperationException($"Cannot reject claim in status {Status}.");

        Status = ClaimStatus.Rejected;
        DecisionReason = reason;
        UpdatedAt = DateTime.UtcNow;
    }
}
