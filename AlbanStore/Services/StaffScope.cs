using AlbanStore.Data;
using Microsoft.EntityFrameworkCore;

namespace AlbanStore.Services;

/// <summary>
/// Which orders a staff member may see/handle: the owner sees everything, a manager only the orders
/// of the single governorate assigned to them (none assigned = nothing).
/// The governorate is always read from the database, never from the login cookie, so an owner's
/// change takes effect immediately.
/// </summary>
public static class StaffScope
{
    public static IQueryable<Order> VisibleTo(this IQueryable<Order> orders, bool isOwner, string? managedGovernorate)
    {
        if (isOwner) return orders;
        if (string.IsNullOrEmpty(managedGovernorate)) return orders.Where(_ => false);
        return orders.Where(o => o.Governorate == managedGovernorate);
    }

    public static Task<string?> ManagedGovernorateAsync(this ApplicationDbContext db, string userId) =>
        db.Users.AsNoTracking().Where(u => u.Id == userId).Select(u => u.ManagedGovernorate).FirstOrDefaultAsync();

    public static Task<bool> IsOwnerAsync(this ApplicationDbContext db, string userId) =>
        (from ur in db.UserRoles
         join r in db.Roles on ur.RoleId equals r.Id
         where ur.UserId == userId && r.Name == Roles.Owner
         select 1).AnyAsync();
}
