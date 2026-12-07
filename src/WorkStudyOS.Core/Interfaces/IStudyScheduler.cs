using WorkStudyOS.Core.Scheduling;

namespace WorkStudyOS.Core.Interfaces;

/// <summary>
/// Builds a realistic study plan from availability + workload.
/// Pure logic: no database, no HTTP. Fully unit-testable.
/// </summary>
public interface IStudyScheduler
{
    IReadOnlyList<PlannedSession> GeneratePlan(PlanRequest request);

    /// <summary>
    /// Re-plan after missed sessions or changed availability.
    /// Missed sessions simply increase RemainingMinutes on their topics,
    /// so recovery = call GeneratePlan again with fresh inputs.
    /// Kept as a named method so the intent is explicit in code.
    /// </summary>
    IReadOnlyList<PlannedSession> RecalculateAfterMissed(PlanRequest request);
}
