using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkStudyOS.Core.Dtos;
using WorkStudyOS.Core.Entities;
using WorkStudyOS.Core.Enums;
using WorkStudyOS.Core.Interfaces;

namespace WorkStudyOS.API.Controllers;

/// <summary>
/// Subjects + topics. Every action is scoped to the signed-in user.
/// </summary>
[Authorize]
[ApiController]
[Route("api/subjects")]
public sealed class SubjectsController : ControllerBase
{
    private readonly ISubjectRepository _subjects;

    public SubjectsController(ISubjectRepository subjects) => _subjects = subjects;

    private string UserId => User.GetUserId();

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var subjects = await _subjects.ListForUserAsync(UserId);
        return Ok(subjects.Select(s => new SubjectResponse(s.Id, s.Name, s.Code, s.Description, s.Colour)));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SubjectCreateRequest request)
    {
        var subject = new Subject
        {
            UserId = UserId,
            Name = request.Name,
            Code = request.Code,
            Description = request.Description,
            Colour = request.Colour
        };
        await _subjects.AddAsync(subject);
        return CreatedAtAction(nameof(List), new SubjectResponse(subject.Id, subject.Name, subject.Code, subject.Description, subject.Colour));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] SubjectUpdateRequest request)
    {
        var subject = await _subjects.GetForUserAsync(id, UserId);
        if (subject is null) return NotFound();

        subject.Name = request.Name;
        subject.Code = request.Code;
        subject.Description = request.Description;
        subject.Colour = request.Colour;
        await _subjects.UpdateAsync(subject);
        return Ok(new SubjectResponse(subject.Id, subject.Name, subject.Code, subject.Description, subject.Colour));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var subject = await _subjects.GetForUserAsync(id, UserId);
        if (subject is null) return NotFound();
        await _subjects.DeleteAsync(subject);
        return NoContent();
    }

    [HttpPost("{id:guid}/topics")]
    public async Task<IActionResult> AddTopic(Guid id, [FromBody] TopicCreateRequest request)
    {
        var subject = await _subjects.GetForUserAsync(id, UserId);
        if (subject is null) return NotFound();

        var topic = new Topic
        {
            SubjectId = id,
            Title = request.Title,
            Difficulty = request.Difficulty,
            EstimatedMinutes = request.EstimatedMinutes,
            SortOrder = request.SortOrder
        };
        subject.Topics.Add(topic);
        await _subjects.UpdateAsync(subject);
        return Ok(new TopicResponse(topic.Id, topic.SubjectId, topic.Title, topic.Difficulty, topic.EstimatedMinutes, topic.CompletedMinutes, topic.RemainingMinutes));
    }

    [HttpGet("{id:guid}/topics")]
    public async Task<IActionResult> ListTopics(Guid id)
    {
        var subject = await _subjects.GetForUserAsync(id, UserId);
        if (subject is null) return NotFound();
        return Ok(subject.Topics.OrderBy(t => t.SortOrder)
            .Select(t => new TopicResponse(t.Id, t.SubjectId, t.Title, t.Difficulty, t.EstimatedMinutes, t.CompletedMinutes, t.RemainingMinutes)));
    }
}
