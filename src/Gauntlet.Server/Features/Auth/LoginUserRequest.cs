namespace Gauntlet.Server.Features.Auth;

public record LoginUserRequest(
    string Email,
    string Password
);