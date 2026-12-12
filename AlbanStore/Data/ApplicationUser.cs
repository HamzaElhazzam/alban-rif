using Microsoft.AspNetCore.Identity;

namespace AlbanStore.Data;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = "";
    public string? Address { get; set; }

    /// <summary>Current loyalty points balance.</summary>
    public int Points { get; set; }

    /// <summary>
    /// For managers: the governorates whose orders this manager handles (set by the owner).
    /// Empty means the manager sees no orders. Ignored for owners and customers.
    /// </summary>
    public List<ManagerGovernorate> ManagedGovernorates { get; set; } = [];

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
