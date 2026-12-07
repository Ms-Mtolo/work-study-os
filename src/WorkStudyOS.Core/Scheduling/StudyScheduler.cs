using WorkStudyOS.Core.Interfaces;

namespace WorkStudyOS.Core.Scheduling;

/// <summary>
/// Availability-first study scheduler.
///
/// How it works:
///  1. Score every topic by urgency: sooner deadline = more urgent,
///     harder topic = slightly more urgent, more remaining work = more urgent.
///  2. Walk free slots chronologically; fill each slot with the most
///     urgent topic until the slot or the daily cap is full.
///  3. Split long topics into SessionLengthMinutes chunks with breaks.
///  4. Never place a session outside a free slot, never exceed MaxMinutesPerDay.
///
/// Recovery: when a session is missed, the API adds its minutes back to
/// the topic's RemainingMinutes and calls GeneratePlan again. The plan
/// automatically shifts forward without overloading any single day.
/// </summary>
public sealed class StudyScheduler : IStudyScheduler
{
    public IReadOnlyList<PlannedSession> GeneratePlan(PlanRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.FreeSlots.Count == 0 || request.Topics.Count == 0)
            return Array.Empty<PlannedSession>();

        var horizonEnd = request.WeekStart.AddDays(request.DaysToPlan);

        // Only topics with work left, only slots inside the horizon, chronological.
        var topics = request.Topics
            .Where(t => t.RemainingMinutes > 0)
            .Select(t => new WorkItem(t, Score(t, request.WeekStart)))
            .OrderByDescending(w => w.Score)
            .ToList();

        var slots = request.FreeSlots
            .Where(s => s.End > request.WeekStart && s.Start < horizonEnd && s.Minutes > 0)
            .OrderBy(s => s.Start)
            .ToList();

        var planned = new List<PlannedSession>();
        var minutesPerDay = new Dictionary<DateOnly, int>();

        foreach (var slot in slots)
        {
            var cursor = slot.Start;
            var slotEnd = slot.End;

            while (cursor < slotEnd)
            {
                var day = DateOnly.FromDateTime(cursor);
                var usedToday = minutesPerDay.GetValueOrDefault(day);
                var remainingToday = request.MaxMinutesPerDay - usedToday;
                if (remainingToday <= 0)
                    break; // Daily cap reached. Move to next slot (likely next day).

                var work = topics.FirstOrDefault(w => w.Remaining > 0);
                if (work is null)
                    break; // Nothing left to schedule.

                var availableInSlot = (int)(slotEnd - cursor).TotalMinutes;
                var chunk = Math.Min(
                    Math.Min(work.Remaining, request.SessionLengthMinutes),
                    Math.Min(availableInSlot, remainingToday));

                if (chunk <= 0)
                    break;

                // Don't create tiny slivers: if less than 15 min fits, stop this slot.
                if (chunk < 15)
                    break;

                var end = cursor.AddMinutes(chunk);
                planned.Add(new PlannedSession
                {
                    SubjectId = work.Topic.SubjectId,
                    TopicId = work.Topic.TopicId,
                    Start = cursor,
                    End = end,
                    Reason = work.Reason
                });

                work.Remaining -= chunk;
                minutesPerDay[day] = usedToday + chunk;
                cursor = end.AddMinutes(request.BreakMinutes);
            }
        }

        return planned;
    }

    public IReadOnlyList<PlannedSession> RecalculateAfterMissed(PlanRequest request)
        => GeneratePlan(request);

    /// <summary>
    /// Urgency score (higher = study sooner).
    /// Deadline proximity dominates; difficulty and remaining volume break ties.
    /// </summary>
    private static double Score(TopicWorkload topic, DateTime weekStart)
    {
        double deadlineScore = 0;
        if (topic.Deadline is { } deadline)
        {
            var daysUntil = (deadline - weekStart).TotalDays;
            // Closer deadline -> bigger score. Overdue topics score highest.
            deadlineScore = Math.Max(0, 1000 - Math.Max(0, daysUntil) * 10);
            if (deadline <= weekStart)
                deadlineScore += 500; // overdue boost
        }
        else
        {
            deadlineScore = 100; // No deadline: still study, but after dated work.
        }

        var difficultyScore = topic.Difficulty * 10;          // Hard (3) = 30
        var volumeScore = Math.Min(50, topic.RemainingMinutes / 10.0); // up to 50
        return deadlineScore + difficultyScore + volumeScore;
    }

    private sealed class WorkItem
    {
        public WorkItem(TopicWorkload topic, double score)
        {
            Topic = topic;
            Score = score;
            Remaining = topic.RemainingMinutes;
            Reason = topic.Deadline is { } d
                ? $"Due {d:yyyy-MM-dd} · {topic.TopicTitle}"
                : $"No deadline · {topic.TopicTitle}";
        }

        public TopicWorkload Topic { get; }
        public double Score { get; }
        public int Remaining { get; set; }
        public string Reason { get; }
    }
}
