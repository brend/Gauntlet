namespace Gauntlet.Server.Features.Auth;

public record CurrentUserResponse(
    Guid Id,
    string Email,
    string DisplayName,
    DateTime CreatedAt,
    string[] Roles
);