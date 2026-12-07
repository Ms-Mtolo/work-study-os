namespace WorkStudyOS.Core.Entities;

/// <summary>
/// An academic subject or module, e.g. "Mathematics" or "Accounting 2".
/// Owned by exactly one user (Architecture Rule 8).
/// </summary>
public class Subject
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Owner. Comes from the JWT "sub" claim. Never trust a client-supplied value.</summary>
    public string UserId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    /// <summary>Optional course/module code, e.g. "MATH201".</summary>
    public string? Code { get; set; }

    public string? Description { get; set; }

    /// <summary>Preferred colour for calendar/UI display, e.g. "#4F46E5".</summary>
    public string? Colour { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Topic> Topics { get; set; } = new List<Topic>();
    public ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();
}
