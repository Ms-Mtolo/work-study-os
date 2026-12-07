namespace WorkStudyOS.Core.Entities;

/// <summary>
/// Aggregated progress for one user + subject. Updated when sessions
/// are completed/missed. Kept as a snapshot so the dashboard stays fast.
/// </summary>
public class StudyProgress
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string UserId { get; set; } = string.Empty;

    public Guid SubjectId { get; set; }
    public Subject? Subject { get; set; }

    public int TotalEstimatedMinutes { get; set; }
    public int CompletedMinutes { get; set; }
    public int CompletedSessions { get; set; }
    public int MissedSessions { get; set; }

    public DateTime? LastStudiedAt { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public double CompletionPercent =>
        TotalEstimatedMinutes <= 0 ? 0 : Math.Round(100.0 * CompletedMinutes / TotalEstimatedMinutes, 1);
}
