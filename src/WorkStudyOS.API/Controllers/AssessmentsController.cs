using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkStudyOS.Core.Dtos;
using WorkStudyOS.Core.Entities;
using WorkStudyOS.Core.Interfaces;

namespace WorkStudyOS.API.Controllers;

/// <summary>Exams, assignments, tests and other deadlines.</summary>
[Authorize]
[ApiController]
[Route("api/assessments")]
public sealed class AssessmentsController : ControllerBase
{
    private readonly IAssessmentRepository _assessments;
    private readonly ISubjectRepository _subjects;

    public AssessmentsController(IAssessmentRepository assessments, ISubjectRepository subjects)
    {
        _assessments = assessments;
        _subjects = subjects;
    }

    private string UserId => User.GetUserId();

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var items = await _assessments.ListForUserAsync(UserId);
        return Ok(items.Select(ToResponse));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AssessmentCreateRequest request)
    {
        var subject = await _subjects.GetForUserAsync(request.SubjectId, UserId);
        if (subject is null) return BadRequest(new { error = "Subject not found." });

        var assessment = new Assessment
        {
            SubjectId = request.SubjectId,
            UserId = UserId,
            Title = request.Title,
            Type = request.Type,
            DueDate = request.DueDate,
            Notes = request.Notes
        };
        await _assessments.AddAsync(assessment);
        return CreatedAtAction(nameof(List), ToResponse(assessment));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] AssessmentUpdateRequest request)
    {
        var assessment = await _assessments.GetForUserAsync(id, UserId);
        if (assessment is null) return NotFound();

        assessment.Title = request.Title;
        assessment.Type = request.Type;
        assessment.DueDate = request.DueDate;
        assessment.Notes = request.Notes;
        assessment.IsCompleted = request.IsCompleted;
        await _assessments.UpdateAsync(assessment);
        return Ok(ToResponse(assessment));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var assessment = await _assessments.GetForUserAsync(id, UserId);
        if (assessment is null) return NotFound();
        await _assessments.DeleteAsync(assessment);
        return NoContent();
    }

    private static AssessmentResponse ToResponse(Assessment a)
        => new(a.Id, a.SubjectId, a.Title, a.Type, a.DueDate, a.Notes, a.IsCompleted);
}
