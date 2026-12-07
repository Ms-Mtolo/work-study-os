namespace WorkStudyOS.Core.Dtos;

public sealed record SubjectProgressResponse(Guid SubjectId, string SubjectName, int TotalEstimatedMinutes, int CompletedMinutes, int CompletedSessions, int MissedSessions, double CompletionPercent, DateTime? LastStudiedAt);
public sealed record DashboardResponse(IReadOnlyList<AssessmentResponse> UpcomingAssessments, IReadOnlyList<StudySessionResponse> UpcomingSessions, IReadOnlyList<SubjectProgressResponse> ProgressBySubject, int CompletedThisWeek, int MissedThisWeek);
