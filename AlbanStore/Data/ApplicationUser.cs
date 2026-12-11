using Microsoft.AspNetCore.Identity;

namespace AlbanStore.Data;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = "";
    public string? Address { get; set; }

    /// <summary>Current loyalty points balance.</summary>
    public int Points { get; set; }

    /// <summary>
    /// For managers: the one governorate whose orders this manager handles (set by the owner).
    /// Null means no governorate yet, so the manager sees no orders. Ignored for owners and customers.
    /// </summary>
    public string? ManagedGovernorate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
