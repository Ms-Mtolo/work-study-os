using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkStudyOS.Core.Dtos;
using WorkStudyOS.Core.Entities;
using WorkStudyOS.Core.Enums;
using WorkStudyOS.Core.Interfaces;

namespace WorkStudyOS.API.Controllers;

/// <summary>
/// Availability: work shifts, classes, personal commitments, rest,
/// and windows available for study.
/// </summary>
[Authorize]
[ApiController]
[Route("api/availability")]
public sealed class AvailabilityController : ControllerBase
{
    private readonly IAvailabilityRepository _availability;

    public AvailabilityController(IAvailabilityRepository availability) => _availability = availability;

    private string UserId => User.GetUserId();

    [HttpGet("blocks")]
    public async Task<IActionResult> ListBlocks()
    {
        var blocks = await _availability.ListForUserAsync(UserId);
        return Ok(blocks.Select(b => new AvailabilityBlockResponse(b.Id, b.Type, b.Title, b.Start, b.End, b.IsRecurring, b.DayOfWeek)));
    }

    [HttpPost("blocks")]
    public async Task<IActionResult> AddBlock([FromBody] AvailabilityBlockCreateRequest request)
    {
        if (request.End <= request.Start)
            return BadRequest(new { error = "End must be after Start." });

        var block = new AvailabilityBlock
        {
            UserId = UserId,
            Type = request.Type,
            Title = request.Title,
            Start = request.Start,
            End = request.End,
            IsRecurring = request.IsRecurring,
            DayOfWeek = request.DayOfWeek
        };
        await _availability.AddBlockAsync(block);
        return Ok(new AvailabilityBlockResponse(block.Id, block.Type, block.Title, block.Start, block.End, block.IsRecurring, block.DayOfWeek));
    }

    [HttpGet("work-schedules")]
    public async Task<IActionResult> ListWorkSchedules()
    {
        var schedules = await _availability.ListWorkSchedulesAsync(UserId);
        return Ok(schedules.Select(w => new WorkScheduleResponse(w.Id, w.Title, w.DaysOfWeek, w.StartTime, w.EndTime, w.IsActive)));
    }

    [HttpPost("work-schedules")]
    public async Task<IActionResult> AddWorkSchedule([FromBody] WorkScheduleCreateRequest request)
    {
        var schedule = new WorkSchedule
        {
            UserId = UserId,
            Title = request.Title,
            DaysOfWeek = request.DaysOfWeek,
            StartTime = request.StartTime,
            EndTime = request.EndTime
        };
        await _availability.AddWorkScheduleAsync(schedule);
        return Ok(new WorkScheduleResponse(schedule.Id, schedule.Title, schedule.DaysOfWeek, schedule.StartTime, schedule.EndTime, schedule.IsActive));
    }
}
