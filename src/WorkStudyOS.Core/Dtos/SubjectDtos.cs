using WorkStudyOS.Core.Enums;

namespace WorkStudyOS.Core.Dtos;

public sealed record SubjectCreateRequest(string Name, string? Code, string? Description, string? Colour);
public sealed record SubjectUpdateRequest(string Name, string? Code, string? Description, string? Colour);
public sealed record SubjectResponse(Guid Id, string Name, string? Code, string? Description, string? Colour);

public sealed record TopicCreateRequest(string Title, TopicDifficulty Difficulty, int EstimatedMinutes, int SortOrder = 0);
public sealed record TopicResponse(Guid Id, Guid SubjectId, string Title, TopicDifficulty Difficulty, int EstimatedMinutes, int CompletedMinutes, int RemainingMinutes);
