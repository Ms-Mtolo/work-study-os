using WorkStudyOS.Core.Enums;

namespace WorkStudyOS.Core.Dtos;

public sealed record GeneratePlanRequest(DateTime WeekStart, int DaysToPlan = 7, int MaxMinutesPerDay = 180);
public sealed record StudySessionResponse(Guid Id, Guid SubjectId, string SubjectName, Guid? TopicId, string? TopicTitle, DateTime Start, DateTime End, SessionStatus Status, string? Reason);
public sealed record MarkSessionRequest(SessionStatus Status);
