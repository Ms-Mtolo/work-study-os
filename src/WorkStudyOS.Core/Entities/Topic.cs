using WorkStudyOS.Core.Enums;

namespace WorkStudyOS.Core.Entities;

/// <summary>
/// A chapter or topic inside a subject, e.g. "Integration" in Mathematics.
/// </summary>
public class Topic
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid SubjectId { get; set; }
    public Subject? Subject { get; set; }

    public string Title { get; set; } = string.Empty;

    public TopicDifficulty Difficulty { get; set; } = TopicDifficulty.Medium;

    /// <summary>Estimated total minutes needed to learn this topic.</summary>
    public int EstimatedMinutes { get; set; }

    /// <summary>Minutes the student has already studied on this topic.</summary>
    public int CompletedMinutes { get; set; }

    /// <summary>Optional ordering for display (1, 2, 3...).</summary>
    public int SortOrder { get; set; }

    /// <summary>Remaining minutes still to study. Derived, never stored.</summary>
    public int RemainingMinutes => Math.Max(0, EstimatedMinutes - CompletedMinutes);

    public bool IsComplete => RemainingMinutes == 0;
}
