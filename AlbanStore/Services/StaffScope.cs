using AlbanStore.Data;
using Microsoft.EntityFrameworkCore;

namespace AlbanStore.Services;

/// <summary>
/// Which orders a staff member may see/handle: the owner sees everything, a manager only the orders
/// of the governorates assigned to them (none assigned = nothing).
/// The governorates are always read from the database, never from the login cookie, so an owner's
/// change takes effect immediately.
/// </summary>
public static class StaffScope
{
    public static IQueryable<Order> VisibleTo(this IQueryable<Order> orders, bool isOwner, IReadOnlyCollection<string> managedGovernorates)
    {
        if (isOwner) return orders;
        if (managedGovernorates.Count == 0) return orders.Where(_ => false);
        var list = managedGovernorates.ToList();
        return orders.Where(o => list.Contains(o.Governorate));
    }

    public static async Task<List<string>> ManagedGovernoratesAsync(this ApplicationDbContext db, string userId) =>
        await db.ManagerGovernorates.AsNoTracking().Where(m => m.UserId == userId)
            .Select(m => m.Governorate).ToListAsync();

    public static Task<bool> IsOwnerAsync(this ApplicationDbContext db, string userId) =>
        (from ur in db.UserRoles
         join r in db.Roles on ur.RoleId equals r.Id
         where ur.UserId == userId && r.Name == Roles.Owner
         select 1).AnyAsync();
}
