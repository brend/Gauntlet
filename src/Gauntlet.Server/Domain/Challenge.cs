namespace Gauntlet.Server.Domain;

public class Challenge
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public string Slug { get; set; } = "";
    public string Description { get; set; } = "";
    public string Type { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    public Guid CreatedById { get; set; }
    public ApplicationUser CreatedByUser { get; set; } = null!;
    public List<Participation> Participations { get; set; } = null!;
}