namespace WorkStudyOS.Core.Entities;

/// <summary>
/// A recurring weekly work pattern, e.g. "Mon-Fri 08:00-17:00".
/// Kept separate from AvailabilityBlock so the UI can offer a friendly
/// "my work schedule" form; the API expands it into AvailabilityBlocks
/// (Type = Work) that the scheduler understands.
/// </summary>
public class WorkSchedule
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string UserId { get; set; } = string.Empty;

    public string Title { get; set; } = "Work";

    /// <summary>Days this schedule applies to, e.g. [1,2,3,4,5] for Mon-Fri.</summary>
    public List<int> DaysOfWeek { get; set; } = new();

    /// <summary>Shift start time (e.g. 08:00). Stored as TimeSpan.</summary>
    public TimeSpan StartTime { get; set; } = new(8, 0, 0);

    public TimeSpan EndTime { get; set; } = new(17, 0, 0);

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
