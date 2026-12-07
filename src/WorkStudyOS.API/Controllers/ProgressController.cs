using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkStudyOS.Core.Dtos;
using WorkStudyOS.Core.Interfaces;

namespace WorkStudyOS.API.Controllers;

/// <summary>Dashboard data: upcoming assessments/sessions + progress by subject.</summary>
[Authorize]
[ApiController]
[Route("api/progress")]
public sealed class ProgressController : ControllerBase
{
    private readonly IAssessmentRepository _assessments;
    private readonly IStudySessionRepository _sessions;
    private readonly IProgressRepository _progress;
    private readonly ISubjectRepository _subjects;

    public ProgressController(
        IAssessmentRepository assessments,
        IStudySessionRepository sessions,
        IProgressRepository progress,
        ISubjectRepository subjects)
    {
        _assessments = assessments;
        _sessions = sessions;
        _progress = progress;
        _subjects = subjects;
    }

    private string UserId => User.GetUserId();

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var now = DateTime.UtcNow;
        var assessments = await _assessments.ListForUserAsync(UserId);
        var sessions = await _sessions.ListForUserAsync(UserId, now.AddDays(-7), now.AddDays(14));
        var progress = await _progress.ListForUserAsync(UserId);
        var subjects = await _subjects.ListForUserAsync(UserId);

        var upcomingAssessments = assessments
            .Where(a => !a.IsCompleted && a.DueDate >= now)
            .OrderBy(a => a.DueDate).Take(5)
            .Select(a => new AssessmentResponse(a.Id, a.SubjectId, a.Title, a.Type, a.DueDate, a.Notes, a.IsCompleted));

        var upcomingSessions = sessions
            .Where(s => s.Start >= now)
            .OrderBy(s => s.Start).Take(10)
            .Select(s => new StudySessionResponse(s.Id, s.SubjectId, s.Subject?.Name ?? string.Empty, s.TopicId, s.Topic?.Title, s.Start, s.End, s.Status, s.Reason));

        var progressBySubject = subjects.Select(s =>
        {
            var p = progress.FirstOrDefault(x => x.SubjectId == s.Id);
            var total = s.Topics.Sum(t => t.EstimatedMinutes);
            var completed = s.Topics.Sum(t => t.CompletedMinutes);
            return new SubjectProgressResponse(
                s.Id, s.Name, total, completed,
                p?.CompletedSessions ?? 0, p?.MissedSessions ?? 0,
                total <= 0 ? 0 : Math.Round(100.0 * completed / total, 1),
                p?.LastStudiedAt);
        });

        var completedThisWeek = sessions.Count(s => s.Status == WorkStudyOS.Core.Enums.SessionStatus.Completed && s.Start >= now.AddDays(-7));
        var missedThisWeek = sessions.Count(s => s.Status == WorkStudyOS.Core.Enums.SessionStatus.Missed && s.Start >= now.AddDays(-7));

        return Ok(new DashboardResponse(upcomingAssessments.ToList(), upcomingSessions.ToList(), progressBySubject.ToList(), completedThisWeek, missedThisWeek));
    }
}
