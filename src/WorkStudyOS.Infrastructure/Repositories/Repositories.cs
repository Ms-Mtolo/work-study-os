using Microsoft.EntityFrameworkCore;
using WorkStudyOS.Core.Entities;
using WorkStudyOS.Core.Interfaces;
using WorkStudyOS.Infrastructure.Data;

namespace WorkStudyOS.Infrastructure.Repositories;

/// <summary>
/// EF Core repository implementations. Every query is scoped by UserId
/// so one user can never read another user's data (Architecture Rule 8).
/// </summary>
public sealed class SubjectRepository : ISubjectRepository
{
    private readonly AppDbContext _db;
    public SubjectRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<Subject>> ListForUserAsync(string userId, CancellationToken ct = default)
        => await _db.Subjects.AsNoTracking().Include(s => s.Topics)
            .Where(s => s.UserId == userId).OrderBy(s => s.Name).ToListAsync(ct);

    public async Task<Subject?> GetForUserAsync(Guid id, string userId, CancellationToken ct = default)
        => await _db.Subjects.Include(s => s.Topics)
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId, ct);

    public async Task AddAsync(Subject subject, CancellationToken ct = default)
    { _db.Subjects.Add(subject); await _db.SaveChangesAsync(ct); }

    public async Task UpdateAsync(Subject subject, CancellationToken ct = default)
    { _db.Subjects.Update(subject); await _db.SaveChangesAsync(ct); }

    public async Task DeleteAsync(Subject subject, CancellationToken ct = default)
    { _db.Subjects.Remove(subject); await _db.SaveChangesAsync(ct); }
}

public sealed class AssessmentRepository : IAssessmentRepository
{
    private readonly AppDbContext _db;
    public AssessmentRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<Assessment>> ListForUserAsync(string userId, CancellationToken ct = default)
        => await _db.Assessments.AsNoTracking()
            .Where(a => a.UserId == userId).OrderBy(a => a.DueDate).ToListAsync(ct);

    public async Task<Assessment?> GetForUserAsync(Guid id, string userId, CancellationToken ct = default)
        => await _db.Assessments.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId, ct);

    public async Task AddAsync(Assessment assessment, CancellationToken ct = default)
    { _db.Assessments.Add(assessment); await _db.SaveChangesAsync(ct); }

    public async Task UpdateAsync(Assessment assessment, CancellationToken ct = default)
    { _db.Assessments.Update(assessment); await _db.SaveChangesAsync(ct); }

    public async Task DeleteAsync(Assessment assessment, CancellationToken ct = default)
    { _db.Assessments.Remove(assessment); await _db.SaveChangesAsync(ct); }
}

public sealed class AvailabilityRepository : IAvailabilityRepository
{
    private readonly AppDbContext _db;
    public AvailabilityRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<AvailabilityBlock>> ListForUserAsync(string userId, CancellationToken ct = default)
        => await _db.AvailabilityBlocks.AsNoTracking()
            .Where(b => b.UserId == userId).OrderBy(b => b.Start).ToListAsync(ct);

    public async Task<IReadOnlyList<WorkSchedule>> ListWorkSchedulesAsync(string userId, CancellationToken ct = default)
        => await _db.WorkSchedules.AsNoTracking()
            .Where(w => w.UserId == userId).ToListAsync(ct);

    public async Task AddBlockAsync(AvailabilityBlock block, CancellationToken ct = default)
    { _db.AvailabilityBlocks.Add(block); await _db.SaveChangesAsync(ct); }

    public async Task AddWorkScheduleAsync(WorkSchedule schedule, CancellationToken ct = default)
    { _db.WorkSchedules.Add(schedule); await _db.SaveChangesAsync(ct); }

    public async Task DeleteBlockAsync(AvailabilityBlock block, CancellationToken ct = default)
    { _db.AvailabilityBlocks.Remove(block); await _db.SaveChangesAsync(ct); }
}

public sealed class StudySessionRepository : IStudySessionRepository
{
    private readonly AppDbContext _db;
    public StudySessionRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<StudySession>> ListForUserAsync(string userId, DateTime from, DateTime to, CancellationToken ct = default)
        => await _db.StudySessions.AsNoTracking()
            .Include(s => s.Subject).Include(s => s.Topic)
            .Where(s => s.UserId == userId && s.Start >= from && s.Start < to)
            .OrderBy(s => s.Start).ToListAsync(ct);

    public async Task<StudySession?> GetForUserAsync(Guid id, string userId, CancellationToken ct = default)
        => await _db.StudySessions.Include(s => s.Subject).Include(s => s.Topic)
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId, ct);

    public async Task AddRangeAsync(IEnumerable<StudySession> sessions, CancellationToken ct = default)
    { _db.StudySessions.AddRange(sessions); await _db.SaveChangesAsync(ct); }

    public async Task UpdateAsync(StudySession session, CancellationToken ct = default)
    { _db.StudySessions.Update(session); await _db.SaveChangesAsync(ct); }
}

public sealed class ProgressRepository : IProgressRepository
{
    private readonly AppDbContext _db;
    public ProgressRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<StudyProgress>> ListForUserAsync(string userId, CancellationToken ct = default)
        => await _db.StudyProgress.AsNoTracking().Include(p => p.Subject)
            .Where(p => p.UserId == userId).ToListAsync(ct);

    public async Task<StudyProgress?> GetForUserSubjectAsync(string userId, Guid subjectId, CancellationToken ct = default)
        => await _db.StudyProgress.Include(p => p.Subject)
            .FirstOrDefaultAsync(p => p.UserId == userId && p.SubjectId == subjectId, ct);

    public async Task UpsertAsync(StudyProgress progress, CancellationToken ct = default)
    {
        var existing = await _db.StudyProgress
            .FirstOrDefaultAsync(p => p.UserId == progress.UserId && p.SubjectId == progress.SubjectId, ct);
        if (existing is null)
            _db.StudyProgress.Add(progress);
        else
        {
            existing.TotalEstimatedMinutes = progress.TotalEstimatedMinutes;
            existing.CompletedMinutes = progress.CompletedMinutes;
            existing.CompletedSessions = progress.CompletedSessions;
            existing.MissedSessions = progress.MissedSessions;
            existing.LastStudiedAt = progress.LastStudiedAt;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        await _db.SaveChangesAsync(ct);
    }
}
