using WorkStudyOS.Core.Enums;

namespace WorkStudyOS.Core.Entities;

/// <summary>
/// A single block of time in the user's week: work shift, class,
/// personal commitment, rest, or a window available for study.
/// Recurring blocks are expanded into concrete blocks by the API
/// (see AvailabilityController) before being sent to the scheduler.
/// </summary>
public class AvailabilityBlock
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string UserId { get; set; } = string.Empty;

    public BlockType Type { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateTime Start { get; set; }
    public DateTime End { get; set; }

    /// <summary>True when this block repeats weekly (e.g. every Monday 18:00-22:00 shift).</summary>
    public bool IsRecurring { get; set; }

    /// <summary>Day of week for recurring blocks (Monday = 1 ... Sunday = 7). Null for one-off blocks.</summary>
    public int? DayOfWeek { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
