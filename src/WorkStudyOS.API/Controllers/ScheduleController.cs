using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkStudyOS.Core.Dtos;
using WorkStudyOS.Core.Entities;
using WorkStudyOS.Core.Enums;
using WorkStudyOS.Core.Interfaces;
using WorkStudyOS.Core.Scheduling;

namespace WorkStudyOS.API.Controllers;

/// <summary>
/// Weekly study planning + session completion/miss + recovery.
/// The API assembles a PlanRequest from the database and lets the
/// Core scheduler decide what to study when.
/// </summary>
[Authorize]
[ApiController]
[Route("api/schedule")]
public sealed class ScheduleController : ControllerBase
{
    private readonly ISubjectRepository _subjects;
    private readonly IAssessmentRepository _assessments;
    private readonly IAvailabilityRepository _availability;
    private readonly IStudySessionRepository _sessions;
    private readonly IProgressRepository _progress;
    private readonly IStudyScheduler _scheduler;

    public ScheduleController(
        ISubjectRepository subjects,
        IAssessmentRepository assessments,
        IAvailabilityRepository availability,
        IStudySessionRepository sessions,
        IProgressRepository progress,
        IStudyScheduler scheduler)
    {
        _subjects = subjects;
        _assessments = assessments;
        _availability = availability;
        _sessions = sessions;
        _progress = progress;
        _scheduler = scheduler;
    }

    private string UserId => User.GetUserId();

    [HttpGet("week")]
    public async Task<IActionResult> GetWeek([FromQuery] DateTime weekStart)
    {
        var start = weekStart == default ? DateTime.UtcNow.Date : weekStart.Date;
        var sessions = await _sessions.ListForUserAsync(UserId, start, start.AddDays(7));
        return Ok(sessions.Select(ToResponse));
    }

    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromBody] GeneratePlanRequest request)
    {
        var weekStart = request.WeekStart.Date;
        var plan = await BuildPlanAsync(weekStart, request.DaysToPlan, request.MaxMinutesPerDay);

        // Persist the plan so the dashboard + week view can show it.
        var entities = plan.Select(p => new StudySession
        {
            UserId = UserId,
            SubjectId = p.SubjectId,
            TopicId = p.TopicId,
            Start = p.Start,
            End = p.End,
            Status = SessionStatus.Scheduled,
            Reason = p.Reason
        }).ToList();

        if (entities.Count > 0)
            await _sessions.AddRangeAsync(entities);

        return Ok(entities.Select(ToResponse));
    }

    [HttpPost("{id:guid}/mark")]
    public async Task<IActionResult> Mark(Guid id, [FromBody] MarkSessionRequest request)
    {
        var session = await _sessions.GetForUserAsync(id, UserId);
        if (session is null) return NotFound();

        session.Status = request.Status;
        session.CompletedAt = request.Status == SessionStatus.Completed ? DateTime.UtcNow : null;
        await _sessions.UpdateAsync(session);

        // Update topic + subject progress.
        await RefreshProgressAsync(session);

        // Recovery: if a session was missed, re-plan the rest of the week
        // so the missed minutes shift forward instead of piling up.
        if (request.Status == SessionStatus.Missed)
        {
            var weekStart = session.Start.Date;
            var remainingDays = Math.Max(1, 7 - (session.Start.Date - weekStart).Days);
            var replanned = await BuildPlanAsync(weekStart, remainingDays, 180);
            var entities = replanned.Select(p => new StudySession
            {
                UserId = UserId,
                SubjectId = p.SubjectId,
                TopicId = p.TopicId,
                Start = p.Start,
                End = p.End,
                Status = SessionStatus.Scheduled,
                Reason = "Recovery: " + p.Reason
            }).ToList();
            if (entities.Count > 0)
                await _sessions.AddRangeAsync(entities);
        }

        return Ok(ToResponse(session));
    }

    // --- Helpers ---

    private async Task<IReadOnlyList<PlannedSession>> BuildPlanAsync(DateTime weekStart, int days, int maxMinutesPerDay)
    {
        var subjects = await _subjects.ListForUserAsync(UserId);
        var assessments = await _assessments.ListForUserAsync(UserId);
        var blocks = await _availability.ListForUserAsync(UserId);
        var workSchedules = await _availability.ListWorkSchedulesAsync(UserId);

        var request = new PlanRequest
        {
            UserId = UserId,
            WeekStart = weekStart,
            DaysToPlan = days,
            MaxMinutesPerDay = maxMinutesPerDay,
            FreeSlots = BuildFreeSlots(weekStart, days, blocks, workSchedules),
            Topics = BuildTopicWorkloads(subjects, assessments)
        };

        return _scheduler.GeneratePlan(request);
    }

    private static List<FreeSlot> BuildFreeSlots(DateTime weekStart, int days, IReadOnlyList<AvailabilityBlock> blocks, IReadOnlyList<WorkSchedule> workSchedules)
    {
        var slots = new List<FreeSlot>();
        var horizonEnd = weekStart.AddDays(days);

        // Explicit study-available windows.
        foreach (var b in blocks.Where(b => b.Type == BlockType.StudyAvailable && b.End > weekStart && b.Start < horizonEnd))
            slots.Add(new FreeSlot { Start = b.Start, End = b.End });

        // Work schedules expanded into busy time (so they are never used for study).
        var busy = new List<(DateTime Start, DateTime End)>();
        foreach (var b in blocks.Where(b => b.Type != BlockType.StudyAvailable))
            busy.Add((b.Start, b.End));

        for (var day = weekStart; day < horizonEnd; day = day.AddDays(1))
        {
            var dow = (int)day.DayOfWeek; // Sunday=0 ... Saturday=6
            var isoDow = dow == 0 ? 7 : dow; // Monday=1 ... Sunday=7
            foreach (var w in workSchedules.Where(w => w.IsActive && w.DaysOfWeek.Contains(isoDow)))
                busy.Add((day.Add(w.StartTime), day.Add(w.EndTime)));
        }

        // If the user never added study windows, default to evenings 19:00-22:00
        // minus busy time, so the MVP still produces a useful plan.
        if (slots.Count == 0)
        {
            for (var day = weekStart; day < horizonEnd; day = day.AddDays(1))
                slots.Add(new FreeSlot { Start = day.AddHours(19), End = day.AddHours(22) });
        }

        // Subtract busy time from every slot.
        var result = new List<FreeSlot>();
        foreach (var slot in slots)
        {
            var segments = new List<(DateTime Start, DateTime End)> { (slot.Start, slot.End) };
            foreach (var (bs, be) in busy)
            {
                var next = new List<(DateTime, DateTime)>();
                foreach (var (s, e) in segments)
                {
                    if (be <= s || bs >= e) { next.Add((s, e)); continue; }
                    if (bs > s) next.Add((s, bs));
                    if (be < e) next.Add((be, e));
                }
                segments = next;
            }
            foreach (var (s, e) in segments)
                if (e > s) result.Add(new FreeSlot { Start = s, End = e });
        }

        return result.OrderBy(s => s.Start).ToList();
    }

    private static List<TopicWorkload> BuildTopicWorkloads(IReadOnlyList<Subject> subjects, IReadOnlyList<Assessment> assessments)
    {
        var workloads = new List<TopicWorkload>();
        foreach (var subject in subjects)
        {
            var nearestDeadline = assessments
                .Where(a => a.SubjectId == subject.Id && !a.IsCompleted)
                .OrderBy(a => a.DueDate)
                .Select(a => (DateTime?)a.DueDate)
                .FirstOrDefault();

            foreach (var topic in subject.Topics.Where(t => t.RemainingMinutes > 0))
            {
                workloads.Add(new TopicWorkload
                {
                    TopicId = topic.Id,
                    SubjectId = subject.Id,
                    SubjectName = subject.Name,
                    TopicTitle = topic.Title,
                    RemainingMinutes = topic.RemainingMinutes,
                    Difficulty = (int)topic.Difficulty,
                    Deadline = nearestDeadline
                });
            }
        }
        return workloads;
    }

    private async Task RefreshProgressAsync(StudySession session)
    {
        var subject = await _subjects.GetForUserAsync(session.SubjectId, UserId);
        if (subject is null) return;

        if (session.Status == SessionStatus.Completed && session.TopicId is { } topicId)
        {
            var topic = subject.Topics.FirstOrDefault(t => t.Id == topicId);
            if (topic is not null)
            {
                var duration = Math.Max(0, (int)(session.End - session.Start).TotalMinutes);
                topic.CompletedMinutes = Math.Min(topic.EstimatedMinutes, topic.CompletedMinutes + duration);
                await _subjects.UpdateAsync(subject);
            }
        }

        var total = subject.Topics.Sum(t => t.EstimatedMinutes);
        var completed = subject.Topics.Sum(t => t.CompletedMinutes);
        var existing = await _progress.GetForUserSubjectAsync(UserId, subject.Id);

        await _progress.UpsertAsync(new StudyProgress
        {
            UserId = UserId,
            SubjectId = subject.Id,
            TotalEstimatedMinutes = total,
            CompletedMinutes = completed,
            CompletedSessions = (existing?.CompletedSessions ?? 0) + (session.Status == SessionStatus.Completed ? 1 : 0),
            MissedSessions = (existing?.MissedSessions ?? 0) + (session.Status == SessionStatus.Missed ? 1 : 0),
            LastStudiedAt = session.Status == SessionStatus.Completed ? DateTime.UtcNow : existing?.LastStudiedAt
        });
    }

    private static StudySessionResponse ToResponse(StudySession s)
        => new(s.Id, s.SubjectId, s.Subject?.Name ?? string.Empty, s.TopicId, s.Topic?.Title, s.Start, s.End, s.Status, s.Reason);
}
