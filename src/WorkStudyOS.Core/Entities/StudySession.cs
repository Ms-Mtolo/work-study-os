using WorkStudyOS.Core.Enums;

namespace WorkStudyOS.Core.Entities;

/// <summary>
/// A scheduled study session produced by the scheduling engine.
/// </summary>
public class StudySession
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string UserId { get; set; } = string.Empty;

    public Guid SubjectId { get; set; }
    public Subject? Subject { get; set; }

    /// <summary>Optional: the topic this session covers.</summary>
    public Guid? TopicId { get; set; }
    public Topic? Topic { get; set; }

    public DateTime Start { get; set; }
    public DateTime End { get; set; }

    public SessionStatus Status { get; set; } = SessionStatus.Scheduled;

    /// <summary>Why the scheduler placed this session here (for transparency in the UI).</summary>
    public string? Reason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
}
