using WorkStudyOS.Core.Enums;

namespace WorkStudyOS.Core.Entities;

/// <summary>
/// An exam, assignment, test or other academic deadline.
/// </summary>
public class Assessment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid SubjectId { get; set; }
    public Subject? Subject { get; set; }

    /// <summary>Owner (denormalised from Subject for fast queries + privacy checks).</summary>
    public string UserId { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public AssessmentType Type { get; set; } = AssessmentType.Other;

    /// <summary>When the assessment is due (UTC).</summary>
    public DateTime DueDate { get; set; }

    public string? Notes { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
