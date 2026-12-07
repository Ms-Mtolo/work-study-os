using WorkStudyOS.Core.Entities;

namespace WorkStudyOS.Core.Interfaces;

/// <summary>
/// Repository contracts. Implemented in Infrastructure with EF Core.
/// The API depends only on these interfaces (clean architecture).
/// </summary>
public interface ISubjectRepository
{
    Task<IReadOnlyList<Subject>> ListForUserAsync(string userId, CancellationToken ct = default);
    Task<Subject?> GetForUserAsync(Guid id, string userId, CancellationToken ct = default);
    Task AddAsync(Subject subject, CancellationToken ct = default);
    Task UpdateAsync(Subject subject, CancellationToken ct = default);
    Task DeleteAsync(Subject subject, CancellationToken ct = default);
}

public interface IAssessmentRepository
{
    Task<IReadOnlyList<Assessment>> ListForUserAsync(string userId, CancellationToken ct = default);
    Task<Assessment?> GetForUserAsync(Guid id, string userId, CancellationToken ct = default);
    Task AddAsync(Assessment assessment, CancellationToken ct = default);
    Task UpdateAsync(Assessment assessment, CancellationToken ct = default);
    Task DeleteAsync(Assessment assessment, CancellationToken ct = default);
}

public interface IAvailabilityRepository
{
    Task<IReadOnlyList<AvailabilityBlock>> ListForUserAsync(string userId, CancellationToken ct = default);
    Task<IReadOnlyList<WorkSchedule>> ListWorkSchedulesAsync(string userId, CancellationToken ct = default);
    Task AddBlockAsync(AvailabilityBlock block, CancellationToken ct = default);
    Task AddWorkScheduleAsync(WorkSchedule schedule, CancellationToken ct = default);
    Task DeleteBlockAsync(AvailabilityBlock block, CancellationToken ct = default);
}

public interface IStudySessionRepository
{
    Task<IReadOnlyList<StudySession>> ListForUserAsync(string userId, DateTime from, DateTime to, CancellationToken ct = default);
    Task<StudySession?> GetForUserAsync(Guid id, string userId, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<StudySession> sessions, CancellationToken ct = default);
    Task UpdateAsync(StudySession session, CancellationToken ct = default);
}

public interface IProgressRepository
{
    Task<IReadOnlyList<StudyProgress>> ListForUserAsync(string userId, CancellationToken ct = default);
    Task<StudyProgress?> GetForUserSubjectAsync(string userId, Guid subjectId, CancellationToken ct = default);
    Task UpsertAsync(StudyProgress progress, CancellationToken ct = default);
}
