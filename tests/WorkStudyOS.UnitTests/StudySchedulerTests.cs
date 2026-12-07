using WorkStudyOS.Core.Scheduling;

namespace WorkStudyOS.UnitTests;

/// <summary>
/// Unit tests for the scheduling engine (Core only, no database).
/// These prove the three differentiators:
/// availability-first, deadline-aware, recovery-friendly.
/// </summary>
public sealed class StudySchedulerTests
{
    private readonly StudyScheduler _scheduler = new();
    private readonly DateTime _monday = new(2026, 12, 7, 0, 0, 0, DateTimeKind.Utc); // a Monday

    private static TopicWorkload Topic(string title, int minutes, int difficulty = 2, DateTime? deadline = null)
        => new()
        {
            TopicId = Guid.NewGuid(),
            SubjectId = Guid.NewGuid(),
            SubjectName = "Maths",
            TopicTitle = title,
            RemainingMinutes = minutes,
            Difficulty = difficulty,
            Deadline = deadline
        };

    [Fact]
    public void GeneratePlan_NeverSchedulesOutsideFreeSlots()
    {
        var request = new PlanRequest
        {
            WeekStart = _monday,
            FreeSlots = new List<FreeSlot>
            {
                new() { Start = _monday.AddHours(19), End = _monday.AddHours(21) } // 19:00-21:00 only
            },
            Topics = new List<TopicWorkload> { Topic("Algebra", 300) }
        };

        var plan = _scheduler.GeneratePlan(request);

        Assert.NotEmpty(plan);
        Assert.All(plan, s =>
        {
            Assert.True(s.Start >= _monday.AddHours(19));
            Assert.True(s.End <= _monday.AddHours(21));
        });
    }

    [Fact]
    public void GeneratePlan_PrioritisesSoonerDeadline()
    {
        var request = new PlanRequest
        {
            WeekStart = _monday,
            FreeSlots = new List<FreeSlot>
            {
                new() { Start = _monday.AddHours(19), End = _monday.AddHours(20) } // one 60-min slot
            },
            Topics = new List<TopicWorkload>
            {
                Topic("Later exam topic", 60, deadline: _monday.AddDays(30)),
                Topic("Imminent exam topic", 60, deadline: _monday.AddDays(2))
            }
        };

        var plan = _scheduler.GeneratePlan(request);

        Assert.Single(plan);
        Assert.Contains("Imminent exam topic", plan[0].Reason);
    }

    [Fact]
    public void GeneratePlan_RespectsDailyCap()
    {
        var request = new PlanRequest
        {
            WeekStart = _monday,
            MaxMinutesPerDay = 60,
            FreeSlots = new List<FreeSlot>
            {
                new() { Start = _monday.AddHours(9), End = _monday.AddHours(17) } // 8 free hours
            },
            Topics = new List<TopicWorkload> { Topic("Big topic", 600) }
        };

        var plan = _scheduler.GeneratePlan(request);
        var total = plan.Sum(p => (p.End - p.Start).TotalMinutes);

        Assert.True(total <= 60, $"Expected <= 60 minutes, got {total}");
    }

    [Fact]
    public void GeneratePlan_SplitsLongTopicsIntoChunks()
    {
        var request = new PlanRequest
        {
            WeekStart = _monday,
            SessionLengthMinutes = 45,
            MaxMinutesPerDay = 500,
            FreeSlots = new List<FreeSlot>
            {
                new() { Start = _monday.AddHours(9), End = _monday.AddHours(17) }
            },
            Topics = new List<TopicWorkload> { Topic("Long topic", 180) }
        };

        var plan = _scheduler.GeneratePlan(request);

        Assert.True(plan.Count >= 3, $"Expected multiple chunks, got {plan.Count}");
        Assert.All(plan, p => Assert.True((p.End - p.Start).TotalMinutes <= 45));
    }

    [Fact]
    public void GeneratePlan_EmptyInputs_ReturnsEmptyPlan()
    {
        var request = new PlanRequest { WeekStart = _monday };
        Assert.Empty(_scheduler.GeneratePlan(request));
    }

    [Fact]
    public void RecalculateAfterMissed_ShiftsWorkForwardWithoutOverloading()
    {
        // Simulate: topic needed 120 min, 45 min was missed -> 120 min remains.
        // The re-plan must still fit inside the daily cap.
        var request = new PlanRequest
        {
            WeekStart = _monday,
            MaxMinutesPerDay = 90,
            FreeSlots = new List<FreeSlot>
            {
                new() { Start = _monday.AddHours(19), End = _monday.AddHours(22) },
                new() { Start = _monday.AddDays(1).AddHours(19), End = _monday.AddDays(1).AddHours(22) }
            },
            Topics = new List<TopicWorkload> { Topic("Recovery topic", 120) }
        };

        var plan = _scheduler.RecalculateAfterMissed(request);
        var total = plan.Sum(p => (p.End - p.Start).TotalMinutes);

        Assert.True(total <= 180); // 90/day x 2 days
        Assert.True(total > 0);
    }
}
