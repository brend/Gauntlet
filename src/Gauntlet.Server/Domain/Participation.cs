namespace Gauntlet.Server.Domain;

public class Participation
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public Guid ChallengeId { get; set; }
    public Challenge Challenge { get; set; } = null!;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    public List<Submission> Submissions { get; } = [];
}