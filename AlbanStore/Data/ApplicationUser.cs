using Microsoft.AspNetCore.Identity;

namespace AlbanStore.Data;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = "";
    public string? Address { get; set; }

    /// <summary>Current loyalty points balance.</summary>
    public int Points { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
