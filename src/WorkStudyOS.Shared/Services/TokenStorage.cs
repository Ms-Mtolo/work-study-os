namespace WorkStudyOS.Shared.Services;

/// <summary>
/// Holds the JWT for the current session. The Web app stores it in
/// local storage via JS interop; MAUI will use SecureStorage instead.
/// </summary>
public sealed class TokenStorage
{
    public string? AccessToken { get; private set; }

    public void Set(string? token) => AccessToken = token;
    public void Clear() => AccessToken = null;
    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(AccessToken);
}
