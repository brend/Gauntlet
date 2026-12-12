using Gauntlet.Server.Data;
using Gauntlet.Server.Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Gauntlet.Server.Tests;

public sealed class GauntletDbContextTests : IDisposable
{
    private readonly GauntletDbContext db;
    private readonly ApplicationUser creator = new() { Id = Guid.NewGuid(), UserName = "creator" };
    private readonly ApplicationUser participant = new() { UserName = "participant" };
    private readonly Challenge challenge;
    private readonly Participation participation;

    public GauntletDbContextTests()
    {
        var options = new DbContextOptionsBuilder<GauntletDbContext>()
            .UseSqlite("Data Source=:memory:;Foreign Keys=True")
            .Options;
        db = new GauntletDbContext(options);
        db.Database.OpenConnection();
        db.Database.Migrate();

        db.Users.Add(creator);
        challenge = CreateChallenge("first");
        participation = new Participation { User = participant, Challenge = challenge };
        participation.Submissions.Add(new Submission { Content = "solution" });
        db.Participations.Add(participation);
        db.SaveChanges();
        db.ChangeTracker.Clear();
    }

    public void Dispose() => db.Dispose();

    [Fact]
    public void ChallengeGraphRoundTripsWithDistinctCreatorAndParticipant()
    {
        var savedCreator = db.Users
            .Include(u => u.CreatedChallenges)
                .ThenInclude(c => c.Participations)
                    .ThenInclude(p => p.User)
            .Include(u => u.CreatedChallenges)
                .ThenInclude(c => c.Participations)
                    .ThenInclude(p => p.Submissions)
            .Single(u => u.Id == creator.Id);

        var savedChallenge = Assert.Single(savedCreator.CreatedChallenges);
        Assert.Equal(challenge.Id, savedChallenge.Id);
        Assert.Same(savedCreator, savedChallenge.CreatedBy);

        var joined = Assert.Single(savedChallenge.Participations);
        Assert.Equal(participation.Id, joined.Id);
        Assert.Same(savedChallenge, joined.Challenge);
        Assert.Equal(participant.Id, joined.User.Id);
        Assert.Same(joined, Assert.Single(joined.User.Participations));

        var submission = Assert.Single(joined.Submissions);
        Assert.Equal("solution", submission.Content);
        Assert.Same(joined, submission.Participation);
    }

    [Fact]
    public void ChallengeRequiresExistingCreator()
    {
        var orphan = CreateChallenge("orphan");
        orphan.CreatedById = Guid.NewGuid();
        db.Challenges.Add(orphan);

        AssertConstraint("FOREIGN KEY constraint failed");
    }

    [Fact]
    public void ParticipationRequiresExistingUser()
    {
        db.Participations.Add(new Participation { UserId = Guid.NewGuid(), ChallengeId = challenge.Id });

        AssertConstraint("FOREIGN KEY constraint failed");
    }

    [Fact]
    public void ParticipationRequiresExistingChallenge()
    {
        db.Participations.Add(new Participation { UserId = participant.Id, ChallengeId = Guid.NewGuid() });

        AssertConstraint("FOREIGN KEY constraint failed");
    }

    [Fact]
    public void SubmissionRequiresExistingParticipation()
    {
        db.Submissions.Add(new Submission { ParticipationId = Guid.NewGuid(), Content = "solution" });

        AssertConstraint("FOREIGN KEY constraint failed");
    }

    [Fact]
    public void SlugMustBeUniqueAcrossCreators()
    {
        var duplicate = CreateChallenge(challenge.Slug);
        duplicate.CreatedById = participant.Id;
        db.Challenges.Add(duplicate);

        AssertConstraint("UNIQUE constraint failed: Challenges.Slug");
    }

    [Fact]
    public void UserCannotJoinSameChallengeTwice()
    {
        db.Participations.Add(new Participation { UserId = participant.Id, ChallengeId = challenge.Id });

        AssertConstraint("UNIQUE constraint failed: Participations.UserId, Participations.ChallengeId");
    }

    [Fact]
    public void DifferentUsersCanJoinSameChallengeAndOneUserCanJoinMultipleChallenges()
    {
        db.Participations.AddRange(
            new Participation { User = new ApplicationUser { UserName = "other" }, ChallengeId = challenge.Id },
            new Participation { UserId = participant.Id, Challenge = CreateChallenge("second") });
        db.SaveChanges();

        Assert.Equal(2, db.Participations.Count(p => p.ChallengeId == challenge.Id));
        Assert.Equal(2, db.Participations.Count(p => p.UserId == participant.Id));
    }

    [Fact]
    public void CannotDeleteChallengeCreator() =>
        AssertDeleteRestricted(db.Users.Where(u => u.Id == creator.Id));

    [Fact]
    public void CannotDeleteParticipatingUser() =>
        AssertDeleteRestricted(db.Users.Where(u => u.Id == participant.Id));

    [Fact]
    public void CannotDeleteChallengeWithParticipations() =>
        AssertDeleteRestricted(db.Challenges.Where(c => c.Id == challenge.Id));

    [Fact]
    public void CannotDeleteParticipationWithSubmissions() =>
        AssertDeleteRestricted(db.Participations.Where(p => p.Id == participation.Id));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ChallengeMustEndAfterItStarts(int durationSeconds)
    {
        var invalid = CreateChallenge("invalid");
        invalid.EndsAt = invalid.StartsAt.AddSeconds(durationSeconds);
        db.Challenges.Add(invalid);

        AssertConstraint("CHECK constraint failed: CK_Challenges_AvailabilityWindow");
    }

    private Challenge CreateChallenge(string slug)
    {
        var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        return new Challenge
        {
            Title = "Puzzle",
            Slug = slug,
            Description = "Solve the puzzle",
            Type = ChallengeType.Puzzle,
            StartsAt = start,
            EndsAt = start.AddSeconds(1),
            CreatedById = creator.Id,
        };
    }

    private void AssertConstraint(string message)
    {
        var error = Assert.Throws<DbUpdateException>(() => db.SaveChanges());
        var sqlite = Assert.IsType<SqliteException>(error.InnerException);
        Assert.Equal(19, sqlite.SqliteErrorCode);
        Assert.Contains(message, sqlite.Message);
    }

    private static void AssertDeleteRestricted<TEntity>(IQueryable<TEntity> target) where TEntity : class
    {
        var error = Assert.Throws<SqliteException>(() => target.ExecuteDelete());
        Assert.Contains("FOREIGN KEY constraint failed", error.Message);
        Assert.True(target.Any());
    }
}
