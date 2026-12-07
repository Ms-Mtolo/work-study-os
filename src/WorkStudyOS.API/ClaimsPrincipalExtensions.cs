using System.Security.Claims;

namespace WorkStudyOS.API;

/// <summary>
/// Helper to extract the authenticated user's ID from the JWT claims.
/// ASP.NET Core maps JWT "sub" -> ClaimTypes.NameIdentifier by default,
/// so checking both guarantees we never get an empty UserId.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    public static string GetUserId(this ClaimsPrincipal principal) =>
        principal.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? principal.FindFirstValue("sub")
        ?? throw new InvalidOperationException("Authenticated user has no user ID claim.");
}
