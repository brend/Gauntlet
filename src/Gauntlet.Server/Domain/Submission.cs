namespace Gauntlet.Server.Domain;

public class Submission
{
    public Guid Id { get; set; }
    public Guid ParticipationId { get; set; }
    public string Content { get; set; }
    public string Language { get; set; }
    public DateTime SubmittedAt { get; set; }
    public string Status { get; set; }
    public int Score { get; set; }
    public string Feedback { get; set; }
}