namespace Gauntlet.Server.Features.Auth;

public record RegisterUserRequest(
    string Email,
    string DisplayName,
    string Password
);