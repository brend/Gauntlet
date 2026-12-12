namespace Gauntlet.Server.Domain;

public enum SubmissionStatus
{
    Pending,
    Evaluating,
    Accepted,
    Rejected,
    EvaluationFailed,
}

public class Submission
{
    public Guid Id { get; set; }
    public Guid ParticipationId { get; set; }
    public Participation Participation { get; set; } = null!;
    public required string Content { get; set; }
    public string? Language { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public SubmissionStatus Status { get; set; } = SubmissionStatus.Pending;
    public int? Score { get; set; }
    public string? Feedback { get; set; }
}