using WorkStudyOS.Core.Dtos;
using WorkStudyOS.Core.Enums;

namespace WorkStudyOS.Shared.Services;

/// <summary>
/// Shared client-side session & UI state for MAUI Mobile + Blazor Web.
/// Holds the current user's profile, dark-mode toggle, daily study cap,
/// and fallback preview items when running before a live MySQL backend is attached.
/// </summary>
public sealed class UserSessionState
{
    public event Action? OnChange;

    public string DisplayName { get; private set; } = "Boikhantsho";
    public string Email { get; private set; } = "boikhantsho@university.edu";
    public bool IsDarkMode { get; private set; }
    public int DailyStudyLimitMinutes { get; private set; } = 180; // 3.0 hours
    public bool RemindersEnabled { get; private set; } = true;

    public string AvatarInitial =>
        string.IsNullOrWhiteSpace(DisplayName)
            ? (string.IsNullOrWhiteSpace(Email) ? "W" : char.ToUpperInvariant(Email[0]).ToString())
            : char.ToUpperInvariant(DisplayName.Trim()[0]).ToString();

    public void SetUser(string email, string? displayName)
    {
        Email = email;
        DisplayName = !string.IsNullOrWhiteSpace(displayName)
            ? displayName
            : email.Split('@')[0];
        NotifyStateChanged();
    }

    public void ResetToGuest()
    {
        DisplayName = "Boikhantsho";
        Email = "boikhantsho@university.edu";
        NotifyStateChanged();
    }

    public void SetDarkMode(bool enabled)
    {
        if (IsDarkMode == enabled) return;
        IsDarkMode = enabled;
        NotifyStateChanged();
    }

    public void ToggleReminders()
    {
        RemindersEnabled = !RemindersEnabled;
        NotifyStateChanged();
    }

    public void CycleDailyStudyLimit()
    {
        DailyStudyLimitMinutes = DailyStudyLimitMinutes switch
        {
            120 => 180,
            180 => 240,
            _ => 120
        };
        NotifyStateChanged();
    }

    // --- Local interactive items (merged with API items when offline/previewing) ---

    public List<ShiftItem> LocalShifts { get; } = new()
    {
        new("Monday", DayOfWeek.Monday, "Retail shift", "storefront", new TimeSpan(14, 0, 0), new TimeSpan(19, 0, 0), 30),
        new("Wednesday", DayOfWeek.Wednesday, "Retail shift", "storefront", new TimeSpan(14, 0, 0), new TimeSpan(19, 0, 0), 30),
        new("Saturday", DayOfWeek.Saturday, "Campus Library Desk", "local_cafe", new TimeSpan(9, 0, 0), new TimeSpan(14, 0, 0), 15)
    };

    public List<ClassItem> LocalClasses { get; } = new()
    {
        new("Monday", DayOfWeek.Monday, "Programming 201", new TimeSpan(10, 0, 0), new TimeSpan(11, 30, 0)),
        new("Friday", DayOfWeek.Friday, "Programming 201", new TimeSpan(12, 0, 0), new TimeSpan(13, 30, 0))
    };

    public List<DeadlineItem> LocalDeadlines { get; } = new()
    {
        new(Guid.NewGuid(), "Database Systems Test", AssessmentType.Test, new DateTime(2026, 12, 10), 180),
        new(Guid.NewGuid(), "Operating Systems Lab", AssessmentType.Assignment, new DateTime(2026, 12, 14), 240)
    };

    public List<StudySessionResponse> LocalStudySessions { get; } = new()
    {
        new(Guid.NewGuid(), Guid.Empty, "Database Systems", null, "Database Systems Test",
            new DateTime(2026, 12, 7, 19, 30, 0), new DateTime(2026, 12, 7, 21, 0, 0),
            SessionStatus.Scheduled, "Due 2026-12-10 · Database Systems Test"),
        new(Guid.NewGuid(), Guid.Empty, "Database Systems", null, "Database Systems Test",
            new DateTime(2026, 12, 8, 17, 0, 0), new DateTime(2026, 12, 8, 18, 30, 0),
            SessionStatus.Scheduled, "Due 2026-12-10 · Database Systems Test")
    };

    public void AddShift(ShiftItem shift)
    {
        LocalShifts.Add(shift);
        NotifyStateChanged();
    }

    public void AddClass(ClassItem classItem)
    {
        LocalClasses.Add(classItem);
        NotifyStateChanged();
    }

    public void AddDeadline(DeadlineItem deadline)
    {
        LocalDeadlines.Add(deadline);
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}

public sealed record ShiftItem(
    string DayLabel,
    DayOfWeek Day,
    string Title,
    string Icon,
    TimeSpan StartTime,
    TimeSpan EndTime,
    int TravelMinutes)
{
    public double Hours => Math.Max(0, (EndTime - StartTime).TotalHours);
    public string FormattedRange =>
        TravelMinutes > 0
            ? $"{StartTime:hh\\:mm} – {EndTime:hh\\:mm} (+{TravelMinutes}m travel)"
            : $"{StartTime:hh\\:mm} – {EndTime:hh\\:mm}";
}

public sealed record ClassItem(
    string DayLabel,
    DayOfWeek Day,
    string Title,
    TimeSpan StartTime,
    TimeSpan EndTime)
{
    public double Hours => Math.Max(0, (EndTime - StartTime).TotalHours);
    public string FormattedRange => $"{StartTime:hh\\:mm} – {EndTime:hh\\:mm}";
}

public sealed record DeadlineItem(
    Guid Id,
    string Title,
    AssessmentType Type,
    DateTime DueDate,
    int EstimatedMinutes)
{
    public string Icon => Type switch
    {
        AssessmentType.Exam or AssessmentType.Test => "quiz",
        _ => "assignment"
    };

    public string HoursBadge => $"{Math.Max(1, (int)Math.Round(EstimatedMinutes / 60.0))} hrs";
}
