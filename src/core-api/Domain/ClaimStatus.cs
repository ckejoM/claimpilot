namespace ClaimPilot.CoreApi.Domain;

public enum ClaimStatus
{
    Submitted,
    Analyzing,
    PendingApproval,
    Approved,
    Rejected
}
