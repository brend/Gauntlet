using Gauntlet.Server.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Gauntlet.Server.Data;

public class GauntletDbContext(DbContextOptions<GauntletDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Challenge> Challenges => Set<Challenge>();

    public DbSet<Participation> Participations => Set<Participation>();

    public DbSet<Submission> Submissions => Set<Submission>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Challenge>(entity =>
        {
            entity.HasOne(c => c.CreatedBy)
                .WithMany(u => u.CreatedChallenges)
                .HasForeignKey(c => c.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(c => c.Type)
                .HasConversion<string>();

            entity.Property(c => c.Status)
                    .HasConversion<string>();

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Challenges_AvailabilityWindow",
                    "\"EndsAt\" > \"StartsAt\""
                );
            });

            entity.HasIndex(c => c.Slug)
                .IsUnique();
        });

        builder.Entity<Participation>(entity =>
        {
            entity.HasOne(p => p.User)
                .WithMany(u => u.Participations)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.Challenge)
                .WithMany(c => c.Participations)
                .HasForeignKey(p => p.ChallengeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(p => new
            {
                p.UserId,
                p.ChallengeId,
            }).IsUnique();
        });

        builder.Entity<Submission>(entity =>
        {
            entity.HasOne(s => s.Participation)
                .WithMany(p => p.Submissions)
                .HasForeignKey(s => s.ParticipationId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(s => s.Status)
                .HasConversion<string>();
        });
    }
}