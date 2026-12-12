using System.Security.Claims;
using Gauntlet.Server.Domain;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Gauntlet.Server.Features.Auth;

public static class AuthEndpoints
{
    public static RouteGroupBuilder MapAuthEndpoints(
        this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/auth")
            .WithTags("Authentication");

        group.MapPost("/register", RegisterUser)
            .AllowAnonymous();

        group.MapPost("/login", LoginUser)
            .AllowAnonymous();

        group.MapPost("/logout", LogoutUser);

        group.MapGet("/me", GetUserInfo);

        group.MapGet("/csrf", GetCsrfToken)
            .AllowAnonymous();

        return group;
    }

    private static async Task<Results<Created, ValidationProblem, Conflict>>
        RegisterUser(
            RegisterUserRequest request,
            CancellationToken ct
        )
    {
        // return TypedResults.Created();
        // return TypedResults.ValidationProblem(errors);
        // return TypedResults.Conflict();
        throw new NotImplementedException();
    }

    private static async Task<Results<NoContent, UnauthorizedHttpResult>>
        LoginUser(
            LoginUserRequest request,
            CancellationToken ct
        )
    {
        // return TypedResults.NoContent();
        throw new NotImplementedException();
    }

    private static async Task<NoContent>
        LogoutUser(
            CancellationToken ct
        )
    {
        // return TypedResults.NoContent();
        throw new NotImplementedException();
    }

    private static async Task<Results<Ok<CurrentUserResponse>, UnauthorizedHttpResult>>
        GetUserInfo(
            ClaimsPrincipal principal,
            UserManager<ApplicationUser> userManager
        )
    {
        var user = await userManager.GetUserAsync(principal);

        if (user is null)
        {
            return TypedResults.Unauthorized();
        }

        var roles = await userManager.GetRolesAsync(user);

        return TypedResults.Ok(new CurrentUserResponse(
            user.Id,
            user.Email!,
            user.DisplayName,
            user.CreatedAt,
            roles.ToArray()
        ));
    }

    private static Ok<CsrfTokenResponse> GetCsrfToken(
        HttpContext context,
        IAntiforgery antiforgery
    )
    {
        var tokens = antiforgery.GetAndStoreTokens(context);

        context.Response.Headers.CacheControl = "no-store";

        return TypedResults.Ok(
            new CsrfTokenResponse(tokens.RequestToken!)
        );
    }
}