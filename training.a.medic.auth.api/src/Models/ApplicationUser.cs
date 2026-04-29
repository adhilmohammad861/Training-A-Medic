using Microsoft.AspNetCore.Identity;

namespace Training.A.Medic.Auth.Api.Models;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }

    /// <summary>Business flag (e.g. Active, Suspended).</summary>
    public string Status { get; set; } = "Active";
}
