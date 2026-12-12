using Microsoft.AspNetCore.Identity;

namespace Gauntlet.Server.Domain;

public class ApplicationUser : IdentityUser<Guid>
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = "";
    public string Email { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Challenge> CreatedChallenges { get; set; } = null!;
    public List<Participation> Participations { get; set; } = null!;
}