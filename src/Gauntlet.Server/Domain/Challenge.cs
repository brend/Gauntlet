namespace Gauntlet.Server.Domain;

public enum ChallengeType
{
    Puzzle,
    Coding,
}

public enum ChallengeStatus
{
    Draft,
    Published,
    Archived,
}

public class Challenge
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public required string Slug { get; set; }
    public required string Description { get; set; }
    public required ChallengeType Type { get; set; }
    public ChallengeStatus Status { get; set; } = ChallengeStatus.Draft;
    public required DateTime StartsAt { get; set; }
    public required DateTime EndsAt { get; set; }
    public Guid CreatedById { get; set; }
    public ApplicationUser CreatedBy { get; set; } = null!;
    public List<Participation> Participations { get; } = [];
}