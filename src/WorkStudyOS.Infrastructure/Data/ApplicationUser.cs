using Microsoft.AspNetCore.Identity;

namespace WorkStudyOS.Infrastructure.Data;

/// <summary>
/// Identity user. Lives in Infrastructure (not Core) so Core stays
/// free of Identity dependencies. Core entities reference users
/// by UserId string only.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
