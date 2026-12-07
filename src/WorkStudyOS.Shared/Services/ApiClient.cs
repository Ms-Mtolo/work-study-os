using System.Net.Http.Headers;
using System.Net.Http.Json;
using WorkStudyOS.Core.Dtos;

namespace WorkStudyOS.Shared.Services;

/// <summary>
/// Typed client for the WorkStudyOS API. Used by Web (and later MAUI)
/// so UI code never builds URLs or handles auth headers by hand.
/// </summary>
public sealed class ApiClient
{
    private readonly HttpClient _http;
    private readonly TokenStorage _tokens;

    public ApiClient(HttpClient http, TokenStorage tokens)
    {
        _http = http;
        _tokens = tokens;
    }

    private void ApplyAuth()
    {
        if (_tokens.IsAuthenticated)
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _tokens.AccessToken);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", request, ct);
        if (!response.IsSuccessStatusCode) return null;
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>(ct);
        if (auth is not null) _tokens.Set(auth.Token);
        return auth;
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", request, ct);
        if (!response.IsSuccessStatusCode) return null;
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>(ct);
        if (auth is not null) _tokens.Set(auth.Token);
        return auth;
    }

    public async Task<IReadOnlyList<SubjectResponse>> GetSubjectsAsync(CancellationToken ct = default)
    {
        ApplyAuth();
        return await _http.GetFromJsonAsync<List<SubjectResponse>>("api/subjects", ct) ?? new List<SubjectResponse>();
    }

    public async Task<IReadOnlyList<AssessmentResponse>> GetAssessmentsAsync(CancellationToken ct = default)
    {
        ApplyAuth();
        return await _http.GetFromJsonAsync<List<AssessmentResponse>>("api/assessments", ct) ?? new List<AssessmentResponse>();
    }

    public async Task<DashboardResponse?> GetDashboardAsync(CancellationToken ct = default)
    {
        ApplyAuth();
        return await _http.GetFromJsonAsync<DashboardResponse>("api/progress/dashboard", ct);
    }

    public async Task<IReadOnlyList<StudySessionResponse>> GetWeekAsync(DateTime weekStart, CancellationToken ct = default)
    {
        ApplyAuth();
        return await _http.GetFromJsonAsync<List<StudySessionResponse>>($"api/schedule/week?weekStart={weekStart:O}", ct)
            ?? new List<StudySessionResponse>();
    }

    public async Task<IReadOnlyList<StudySessionResponse>> GeneratePlanAsync(GeneratePlanRequest request, CancellationToken ct = default)
    {
        ApplyAuth();
        var response = await _http.PostAsJsonAsync("api/schedule/generate", request, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<StudySessionResponse>>(ct) ?? new List<StudySessionResponse>();
    }
}
