using Microsoft.AspNetCore.Identity;

namespace Gauntlet.Server.Domain;

public class ApplicationUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Challenge> CreatedChallenges { get; } = [];
    public List<Participation> Participations { get; } = [];
}