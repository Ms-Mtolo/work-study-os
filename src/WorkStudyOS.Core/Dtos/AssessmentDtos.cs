using WorkStudyOS.Core.Enums;

namespace WorkStudyOS.Core.Dtos;

public sealed record AssessmentCreateRequest(Guid SubjectId, string Title, AssessmentType Type, DateTime DueDate, string? Notes);
public sealed record AssessmentUpdateRequest(string Title, AssessmentType Type, DateTime DueDate, string? Notes, bool IsCompleted);
public sealed record AssessmentResponse(Guid Id, Guid SubjectId, string Title, AssessmentType Type, DateTime DueDate, string? Notes, bool IsCompleted);
