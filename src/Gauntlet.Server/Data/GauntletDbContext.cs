using Gauntlet.Server.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Gauntlet.Server.Data;

public class GauntletDbContext(DbContextOptions<GauntletDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public virtual DbSet<ApplicationUser> ApplicationUsers { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<ApplicationUser>().HasKey(e => e.Id);

        builder.Entity<Challenge>()
            .HasOne(e => e.CreatedByUser)
            .WithMany(e => e.CreatedChallenges)
            .HasPrincipalKey(e => e.Id);

        builder.Entity<Participation>()
            .HasOne(e => e.User)
            .WithMany(e => e.Participations)
            .HasOne(e => e.Challenge)
            .WithMany(e => e.Participations)
            .HasPrincipalKey(e => e.Id);

        builder.Entity<Submission>()
            .HasPrincipalKey(e => e.Id);
    }
}