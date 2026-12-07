using System.Net.Http.Headers;
using System.Net.Http.Json;
using WorkStudyOS.Core.Dtos;
using WorkStudyOS.Core.Enums;

namespace WorkStudyOS.Shared.Services;

/// <summary>
/// Typed client for the WorkStudyOS API. Used by MAUI Mobile + Blazor Web
/// so UI code never builds URLs or handles auth headers by hand.
/// </summary>
public sealed class ApiClient
{
    private readonly HttpClient _http;
    private readonly TokenStorage _tokens;
    private readonly UserSessionState _session;

    public ApiClient(HttpClient http, TokenStorage tokens, UserSessionState session)
    {
        _http = http;
        _tokens = tokens;
        _session = session;
    }

    public bool IsAuthenticated => _tokens.IsAuthenticated;

    private void ApplyAuth()
    {
        if (_tokens.IsAuthenticated)
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _tokens.AccessToken);
        else
            _http.DefaultRequestHeaders.Authorization = null;
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", request, ct);
        if (!response.IsSuccessStatusCode) return null;
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>(ct);
        if (auth is not null)
        {
            _tokens.Set(auth.Token);
            _session.SetUser(auth.Email, auth.DisplayName);
        }
        return auth;
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", request, ct);
        if (!response.IsSuccessStatusCode) return null;
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>(ct);
        if (auth is not null)
        {
            _tokens.Set(auth.Token);
            _session.SetUser(auth.Email, auth.DisplayName);
        }
        return auth;
    }

    public void Logout()
    {
        _tokens.Clear();
        _http.DefaultRequestHeaders.Authorization = null;
        _session.ResetToGuest();
    }

    public async Task<IReadOnlyList<SubjectResponse>> GetSubjectsAsync(CancellationToken ct = default)
    {
        ApplyAuth();
        return await _http.GetFromJsonAsync<List<SubjectResponse>>("api/subjects", ct) ?? new List<SubjectResponse>();
    }

    public async Task<SubjectResponse?> CreateSubjectAsync(SubjectCreateRequest request, CancellationToken ct = default)
    {
        ApplyAuth();
        var response = await _http.PostAsJsonAsync("api/subjects", request, ct);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<SubjectResponse>(ct);
    }

    public async Task<IReadOnlyList<AssessmentResponse>> GetAssessmentsAsync(CancellationToken ct = default)
    {
        ApplyAuth();
        return await _http.GetFromJsonAsync<List<AssessmentResponse>>("api/assessments", ct) ?? new List<AssessmentResponse>();
    }

    public async Task<AssessmentResponse?> CreateAssessmentAsync(AssessmentCreateRequest request, CancellationToken ct = default)
    {
        ApplyAuth();
        var response = await _http.PostAsJsonAsync("api/assessments", request, ct);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<AssessmentResponse>(ct);
    }

    public async Task<IReadOnlyList<AvailabilityBlockResponse>> GetAvailabilityBlocksAsync(CancellationToken ct = default)
    {
        ApplyAuth();
        return await _http.GetFromJsonAsync<List<AvailabilityBlockResponse>>("api/availability/blocks", ct)
            ?? new List<AvailabilityBlockResponse>();
    }

    public async Task<AvailabilityBlockResponse?> AddAvailabilityBlockAsync(AvailabilityBlockCreateRequest request, CancellationToken ct = default)
    {
        ApplyAuth();
        var response = await _http.PostAsJsonAsync("api/availability/blocks", request, ct);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<AvailabilityBlockResponse>(ct);
    }

    public async Task<IReadOnlyList<WorkScheduleResponse>> GetWorkSchedulesAsync(CancellationToken ct = default)
    {
        ApplyAuth();
        return await _http.GetFromJsonAsync<List<WorkScheduleResponse>>("api/availability/work-schedules", ct)
            ?? new List<WorkScheduleResponse>();
    }

    public async Task<WorkScheduleResponse?> AddWorkScheduleAsync(WorkScheduleCreateRequest request, CancellationToken ct = default)
    {
        ApplyAuth();
        var response = await _http.PostAsJsonAsync("api/availability/work-schedules", request, ct);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<WorkScheduleResponse>(ct);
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

    public async Task<StudySessionResponse?> MarkSessionAsync(Guid sessionId, SessionStatus status, CancellationToken ct = default)
    {
        ApplyAuth();
        var response = await _http.PostAsJsonAsync($"api/schedule/{sessionId}/mark", new MarkSessionRequest(status), ct);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<StudySessionResponse>(ct);
    }
}
