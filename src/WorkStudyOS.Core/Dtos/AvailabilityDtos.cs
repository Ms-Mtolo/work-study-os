using WorkStudyOS.Core.Enums;

namespace WorkStudyOS.Core.Dtos;

public sealed record AvailabilityBlockCreateRequest(BlockType Type, string Title, DateTime Start, DateTime End, bool IsRecurring = false, int? DayOfWeek = null);
public sealed record AvailabilityBlockResponse(Guid Id, BlockType Type, string Title, DateTime Start, DateTime End, bool IsRecurring, int? DayOfWeek);

public sealed record WorkScheduleCreateRequest(string Title, List<int> DaysOfWeek, TimeSpan StartTime, TimeSpan EndTime);
public sealed record WorkScheduleResponse(Guid Id, string Title, List<int> DaysOfWeek, TimeSpan StartTime, TimeSpan EndTime, bool IsActive);
