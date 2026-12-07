namespace WorkStudyOS.Core.Scheduling;

/// <summary>
/// Everything the scheduler needs to build one weekly plan.
/// The API assembles this from the database; the engine itself
/// never touches the database (Architecture Rule 9).
/// </summary>
public sealed class PlanRequest
{
    public string UserId { get; set; } = string.Empty;

    /// <summary>First day of the planning horizon (inclusive, UTC).</summary>
    public DateTime WeekStart { get; set; }

    /// <summary>Number of days to plan (default 7).</summary>
    public int DaysToPlan { get; set; } = 7;

    /// <summary>
    /// Windows where the student CAN study. The API derives these from
    /// StudyAvailable blocks minus Work/Class/Personal/Rest blocks.
    /// </summary>
    public List<FreeSlot> FreeSlots { get; set; } = new();

    /// <summary>Topics that still need study time, with their deadlines.</summary>
    public List<TopicWorkload> Topics { get; set; } = new();

    /// <summary>Max study minutes per day. Prevents overloading (Rule: avoid overwhelming students).</summary>
    public int MaxMinutesPerDay { get; set; } = 180;

    /// <summary>Preferred session length. Long topics are split into chunks of this size.</summary>
    public int SessionLengthMinutes { get; set; } = 45;

    /// <summary>Minimum gap between sessions on the same day (rest break).</summary>
    public int BreakMinutes { get; set; } = 15;
}

/// <summary>A window of time where study is allowed.</summary>
public sealed class FreeSlot
{
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public int Minutes => (int)(End - Start).TotalMinutes;
}

/// <summary>One topic's remaining study need + urgency inputs.</summary>
public sealed class TopicWorkload
{
    public Guid TopicId { get; set; }
    public Guid SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public string TopicTitle { get; set; } = string.Empty;

    /// <summary>Minutes still to study (Estimated - Completed). Missed sessions add back in here.</summary>
    public int RemainingMinutes { get; set; }

    /// <summary>1 = Easy, 2 = Medium, 3 = Hard.</summary>
    public int Difficulty { get; set; } = 2;

    /// <summary>Nearest assessment deadline for this topic's subject. Null = no deadline.</summary>
    public DateTime? Deadline { get; set; }
}

/// <summary>One session the engine proposes.</summary>
public sealed class PlannedSession
{
    public Guid SubjectId { get; set; }
    public Guid? TopicId { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public string Reason { get; set; } = string.Empty;
}
